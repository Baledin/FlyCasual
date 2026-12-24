using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// List of saved replays in the main menu
/// </summary>
public class ReplayPicker : MonoBehaviour
{
    private const int WIDTH = 800;
    private const int HEIGHT = 680;
    private const int REPLAY_HEIGHT = 40;
    private const int DETAILS_HEIGHT = 150;

    private List<ReplayInfo> Replays;
    private Rect? WindowRect;
    private GUIStyle ReplayStyle;
    private GUIStyle DetailsStyle;
    private string Details = "";
    private Vector2 ScrollPosition;
    private EventSystem MenuEventSystem;
    private bool IsReportNotFound;
    private string CopyResult = "To add a replay to a bug report, copy it here and paste it on GitHub. Names of the players are removed.";

    public static void Show()
    {
        if (FindFirstObjectByType<ReplayPicker>() == null) new GameObject("ReplayPicker").AddComponent<ReplayPicker>();
    }

    private void Awake()
    {
        Replays = ReplaysManager.GetReplayFiles().Select(n => new ReplayInfo(n)).ToList();

        // Don't press the buttons of the menu under the window
        MenuEventSystem = EventSystem.current;
        if (MenuEventSystem != null) MenuEventSystem.enabled = false;
    }

    private void OnDestroy()
    {
        if (MenuEventSystem != null) MenuEventSystem.enabled = true;
    }

    private void OnGUI()
    {
        float scale = Mathf.Max(1, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));

        ReplayStyle ??= new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
        DetailsStyle ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, wordWrap = true, normal = { textColor = Color.white } };

        // The window is opened in the center, then the player can drag it
        WindowRect ??= new Rect((Screen.width / scale - WIDTH) / 2, (Screen.height / scale - HEIGHT) / 2, WIDTH, HEIGHT);
        WindowRect = ReplayWindow.Draw(GetInstanceID(), WindowRect.Value, DrawWindow, "Replays");
    }

    private void DrawWindow(int id)
    {
        GUILayout.Label("To play a replay from another player, copy its file here: " + ReplaysManager.DirectoryPath);

        ScrollPosition = GUILayout.BeginScrollView(ScrollPosition);
        if (Replays.Count == 0) GUILayout.Label("No replays are found");
        foreach (ReplayInfo replay in Replays)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(new GUIContent(replay.Summary, replay.Details), ReplayStyle, GUILayout.Width(WIDTH - 200), GUILayout.Height(REPLAY_HEIGHT))) Play(replay.Path);
            if (GUILayout.Button("Copy for bug report", GUILayout.Height(REPLAY_HEIGHT))) CopyForReport(replay);
            GUILayout.EndHorizontal();
        }
        GUILayout.EndScrollView();

        // Tooltip is known only when the window is drawn
        if (Event.current.type == EventType.Repaint) Details = GUI.tooltip;
        GUILayout.Label(Details == "" ? "Point at a replay to see its squads" : Details, DetailsStyle, GUILayout.ExpandWidth(true), GUILayout.Height(DETAILS_HEIGHT));
        GUILayout.Label(CopyResult);

        ReplayController.StartPaused = GUILayout.Toggle(ReplayController.StartPaused, "Start paused");
        if (GUILayout.Button(IsReportNotFound ? "Clipboard has no replay: copy the text of the bug report first" : "Play replay from a copied bug report"))
        {
            string reportedReplay = ReplaysManager.SaveReportedReplay(GUIUtility.systemCopyBuffer);
            IsReportNotFound = reportedReplay == null;
            if (!IsReportNotFound) Play(reportedReplay);
        }
        if (GUILayout.Button("Close")) Destroy(gameObject);

        GUI.DragWindow();
    }

    private void CopyForReport(ReplayInfo info)
    {
        string name = info.Name;
        string replay = ReplayReport.Create(info.Path);

        if (replay == null) CopyResult = $"{name} cannot be read";
        else if (replay.Length > ErrorReport.MAX_REPLAY_LENGTH) CopyResult = $"{name} is too long for GitHub";
        else
        {
            GUIUtility.systemCopyBuffer = ErrorReport.GetReplayText(replay);
            CopyResult = $"{name} is copied, paste it on GitHub with Ctrl+V. It shows squads of both players.";
        }
    }

    private void Play(string path)
    {
        Destroy(gameObject);
        GameController.StartBattle(ReplaysMode.Read, path);
    }
}
