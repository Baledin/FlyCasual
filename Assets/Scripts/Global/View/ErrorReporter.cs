using GameModes;
using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class ErrorReporter : MonoBehaviour
{
    private const string ISSUE_URL = "https://github.com/Baledin/FlyCasual/issues/new";
    private const int MAX_TITLE_LENGTH = 100;
    // GitHub fails to open too long links if the player is not signed in
    private const int MAX_ERROR_LENGTH = 1500;

    public static ErrorReporter Instance;
    public GameObject ErrorReportPanel;
    public Text ErrorText;
    public Button OpenReplayLocationButton;
    public Button ReportButton;
    public Button CloseButton;


    public void Awake()
    {
        // Main menu creates another GlobalUI each time it is opened, and that copy is destroyed when a battle is loaded.
        // Only the first one is always present.
        if (Instance == null) Instance = this;

        OpenReplayLocationButton.onClick.AddListener(OpenReplayLocationButtonEffect);
        ReportButton.onClick.AddListener(ReportButtonEffect);
        CloseButton.onClick.AddListener(CloseButtonEffect);

        // The button is disabled in the scene
        ReportButton.gameObject.SetActive(true);
        SetButtonPosition(ReportButton, -150);
        SetButtonPosition(CloseButton, 150);
    }

    private static void SetButtonPosition(Button button, float x)
    {
        ((RectTransform)button.transform).anchoredPosition = new Vector2(x, 0);
    }

    private void OpenReplayLocationButtonEffect()
    {
        try
        {
            Process.Start(Application.persistentDataPath + "/Second Edition/Replays");
        }
        catch (Exception)
        {
            Messages.ShowError("Cannot open file location");
        }
    }

    private void ReportButtonEffect()
    {
        string error = ErrorText.text.Trim();
        string title = Telemetry.Truncate(error.Split('\n')[0].Trim(), MAX_TITLE_LENGTH);

        Application.OpenURL($"{ISSUE_URL}?title={Uri.EscapeDataString(title)}&body={Uri.EscapeDataString(GetReportText(error))}");
    }

    /// <summary>
    /// Sections are the same as in the template of bug reports (.github/ISSUE_TEMPLATE/bug_report.md)
    /// </summary>
    private static string GetReportText(string error)
    {
        string onlineGame = GameMode.CurrentGameMode is NetworkGame ? "Yes" : "No";

        return $"**Fly Casual Release Version**\n{Global.CurrentVersion}\n\n" +
            $"**Online Game Mode**\n{onlineGame}\n\n" +
            "**Describe the bug**\n\n\n" +
            "**To Reproduce**\n1. \n\n" +
            "**Expected behavior**\n\n\n" +
            "**Screenshots**\n\n\n" +
            $"**Platform/Device**\n - OS: {SystemInfo.operatingSystem}\n\n" +
            $"**Additional context**\nFormat: {Telemetry.Format}\n```\n{Telemetry.Truncate(error, MAX_ERROR_LENGTH).Trim()}\n```\n";
    }

    private void CloseButtonEffect()
    {
        Instance.ErrorReportPanel.SetActive(false);
    }

    public static void ShowError(string errorText)
    {
        Instance.ErrorReportPanel.SetActive(true);
        Instance.ErrorText.text = errorText;
    }
}
