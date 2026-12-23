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
            if (GUILayout.Button($"{Path.GetFileNameWithoutExtension(path)}   {description}")) Play(path);
        }
        GUILayout.EndScrollView();

        ReplayController.StartPaused = GUILayout.Toggle(ReplayController.StartPaused, "Start paused");
        if (GUILayout.Button(IsReportNotFound ? "Clipboard has no replay: copy the text of the bug report first" : "Play replay from a copied bug report"))
        {
            string reportedReplay = ReplaysManager.SaveReportedReplay(GUIUtility.systemCopyBuffer);
            IsReportNotFound = reportedReplay == null;
            if (!IsReportNotFound) Play(reportedReplay);
        }
        if (GUILayout.Button("Close")) Destroy(gameObject);
    }

    private void Play(string path)
    {
        Destroy(gameObject);
        GameController.StartBattle(ReplaysMode.Read, path);
    }
}
