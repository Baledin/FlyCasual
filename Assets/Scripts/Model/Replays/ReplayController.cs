using GameCommands;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Playback controls of a replay. The game always finishes the current command, pause only holds the next one.
/// </summary>
public class ReplayController : MonoBehaviour
{
    private const float STUCK_DELAY = 15f;
    private const KeyCode PAUSE_KEY = KeyCode.F9;
    private const KeyCode STEP_KEY = KeyCode.F10;
    private static readonly float[] Speeds = { 0.5f, 1, 2, 4, 8 };

    private static ReplayController Instance;

    public static bool StartPaused { get; set; }
    public static bool PauseOnError { get; set; } = true;
    public static bool BreakInDebugger { get; set; }

    private bool IsPaused;
    private bool IsStepping;
    private int PauseBefore;
    private int Total;
    private float LastCommandTime;
    private string PauseReason;
    private string PauseBeforeInput = "";
    private Rect WindowRect = new Rect(20, 400, 400, 0);

    public static void Show(int commandsCount)
    {
        if (Instance == null)
        {
            GameObject holder = new GameObject("ReplayController");
            DontDestroyOnLoad(holder);
            Instance = holder.AddComponent<ReplayController>();
        }

        Instance.Total = commandsCount;
        Instance.IsStepping = false;
        Instance.PauseBefore = 0;
        Instance.LastCommandTime = Time.realtimeSinceStartup;
        Instance.SetPaused(StartPaused, "Started paused");
    }

    public static void Hide()
    {
        if (Instance != null) Destroy(Instance.gameObject);
        Instance = null;
    }

    public static bool CanExecuteNextCommand()
    {
        if (ReplaysManager.Mode != ReplaysMode.Read || Instance == null) return true;

        if (Instance.PauseBefore > 0 && GameController.CommandsExecuted + 1 >= Instance.PauseBefore)
        {
            Instance.PauseBefore = 0;
            Instance.SetPaused(true, "Requested command is reached");
        }

        return !Instance.IsPaused || Instance.IsStepping;
    }

    /// <summary>
    /// Is called right before the execution of the command
    /// </summary>
    public static void OnCommandIsExecuted(GameCommand command)
    {
        if (ReplaysManager.Mode != ReplaysMode.Read || Instance == null) return;

        Instance.IsStepping = false;
        Instance.LastCommandTime = Time.realtimeSinceStartup;

        // Step out of this method to get to the execution of the command
        if (BreakInDebugger && Debugger.IsAttached) Debugger.Break();
    }

    private void OnEnable()
    {
        Application.logMessageReceived += CheckError;
        SceneManager.sceneLoaded += CheckScene;
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= CheckError;
        SceneManager.sceneLoaded -= CheckScene;
        Time.timeScale = 1;
    }

    private void CheckError(string text, string stackTrace, LogType type)
    {
        if (!PauseOnError || (type != LogType.Error && type != LogType.Exception) || Console.IsHiddenError(text)) return;

        SetPaused(true, "Error during command #" + GameController.CommandsExecuted);
    }

    private void CheckScene(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu") Hide();
    }

    private void SetPaused(bool isPaused, string reason = "Paused")
    {
        IsPaused = isPaused;
        IsStepping = false;
        PauseReason = reason;
        LastCommandTime = Time.realtimeSinceStartup;
    }

    private void Step()
    {
        SetPaused(true);
        IsStepping = true;
    }

    private void Update()
    {
        if (Input.GetKeyDown(PAUSE_KEY)) SetPaused(!IsPaused);
        if (Input.GetKeyDown(STEP_KEY)) Step();
    }

    private void OnGUI()
    {
        float scale = Mathf.Max(1, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        WindowRect = ReplayWindow.Draw(GetInstanceID(), WindowRect, DrawWindow, "Replay");
    }

    private void DrawWindow(int id)
    {
        GameCommand next = GameController.GetCommand();

        GUILayout.Label($"Command {GameController.CommandsExecuted} of {Total}, round {Phases.RoundCounter}");
        GUILayout.Label($"Now: {Phases.CurrentSubPhase?.GetType().Name ?? "None"} (ID {Phases.CurrentSubPhase?.ID ?? 0})");
        GUILayout.Label(next != null ? $"Next: {next.Type} in {next.SubPhase?.Name ?? "setup"} (ID {next.SubPhaseID})" : "Next: end of the replay");
        GUILayout.Label("Status: " + GetStatus(next));

        GUILayout.BeginHorizontal();
        if (GUILayout.Button(IsPaused ? $"Play ({PAUSE_KEY})" : $"Pause ({PAUSE_KEY})")) SetPaused(!IsPaused);
        if (GUILayout.Button($"Step ({STEP_KEY})")) Step();
        if (GUILayout.Button("Restart")) UI.RestartMatchStatic();
        if (GUILayout.Button("Stop")) Global.ReturnToMainMenu();
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Speed");
        foreach (float speed in Speeds)
        {
            if (GUILayout.Toggle(Mathf.Approximately(Time.timeScale, speed), "x" + speed, GUI.skin.button)) Time.timeScale = speed;
        }
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Play and pause before command #");
        PauseBeforeInput = GUILayout.TextField(PauseBeforeInput, 5, GUILayout.Width(60));
        if (GUILayout.Button("Go") && int.TryParse(PauseBeforeInput, out int number) && number > GameController.CommandsExecuted)
        {
            SetPaused(false);
            PauseBefore = number;
        }
        GUILayout.EndHorizontal();

        PauseOnError = GUILayout.Toggle(PauseOnError, "Pause on error");
        BreakInDebugger = GUILayout.Toggle(BreakInDebugger, "Break in attached debugger before each command");

        GUI.DragWindow();
    }

    private string GetStatus(GameCommand next)
    {
        if (next == null) return "Finished";
        if (IsPaused && !IsStepping) return PauseReason;

        float delay = Time.realtimeSinceStartup - LastCommandTime;
        if (delay < STUCK_DELAY) return "Playing";

        // Replay went another way than the original game, or the game is stuck in the same way as the original one
        return $"No progress for {delay:0} s. {GameController.LastMessage}";
    }
}
