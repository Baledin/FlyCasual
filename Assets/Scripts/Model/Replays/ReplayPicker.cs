using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// List of saved replays in the main menu
/// </summary>
public class ReplayPicker : MonoBehaviour
{
    private List<(string Path, string Description)> Replays;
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
        Replays = ReplaysManager.GetReplayFiles().Select(n => (n, ReplaysManager.GetDescription(n))).ToList();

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

        Rect window = new Rect((Screen.width / scale - 700) / 2, (Screen.height / scale - 500) / 2, 700, 500);
        GUILayout.Window(GetInstanceID(), window, DrawWindow, "Replays");
    }

    private void DrawWindow(int id)
    {
        GUILayout.Label("To play a replay from another player, copy its file here: " + ReplaysManager.DirectoryPath);

        ScrollPosition = GUILayout.BeginScrollView(ScrollPosition);
        if (Replays.Count == 0) GUILayout.Label("No replays are found");
        foreach ((string path, string description) in Replays)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button($"{Path.GetFileNameWithoutExtension(path)}   {description}")) Play(path);
            if (GUILayout.Button("Copy for bug report", GUILayout.Width(150))) CopyForReport(path);
            GUILayout.EndHorizontal();
        }
        GUILayout.EndScrollView();
        GUILayout.Label(CopyResult);

        ReplayController.StartPaused = GUILayout.Toggle(ReplayController.StartPaused, "Start paused");
        if (GUILayout.Button(IsReportNotFound ? "Clipboard has no replay: copy the text of the bug report first" : "Play replay from a copied bug report"))
        {
            string reportedReplay = ReplaysManager.SaveReportedReplay(GUIUtility.systemCopyBuffer);
            IsReportNotFound = reportedReplay == null;
            if (!IsReportNotFound) Play(reportedReplay);
        }
        if (GUILayout.Button("Close")) Destroy(gameObject);
    }

    private void CopyForReport(string path)
    {
        string name = Path.GetFileNameWithoutExtension(path);
        string replay = ReplayReport.Create(path);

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
