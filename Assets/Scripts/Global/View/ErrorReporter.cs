using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ErrorReporter : MonoBehaviour
{
    private const string ISSUE_URL = "https://github.com/Baledin/FlyCasual/issues/new?body=";
    // GitHub fails to open longer links if the player is not signed in (tested: 6000 is opened, 7000 is not)
    private const int MAX_LINK_LENGTH = 6000;
    // Limit of GitHub is 65536 for the whole text of an issue
    private const int MAX_REPLAY_TEXT_LENGTH = 60000;

    public static ErrorReporter Instance;
    public GameObject ErrorReportPanel;
    public Text ErrorText;
    public Button OpenReplayLocationButton;
    public Button ReportButton;
    public Button CloseButton;
    private Button ReportWithReplayButton;
    private Text ReplayNote;


    public void Awake()
    {
        Instance = this;

        CreateReplayOption();

        OpenReplayLocationButton.onClick.AddListener(OpenReplayLocationButtonEffect);
        ReportButton.onClick.AddListener(() => Report(withReplay: false));
        ReportWithReplayButton.onClick.AddListener(() => Report(withReplay: true));
        CloseButton.onClick.AddListener(CloseButtonEffect);
    }

    /// <summary>
    /// Replay has squads of both players, so it is sent only if the player chooses it
    /// </summary>
    private void CreateReplayOption()
    {
        ReportWithReplayButton = Instantiate(ReportButton, ReportButton.transform.parent);
        ReportWithReplayButton.name = "ReportWithReplayButton";
        Text buttonText = ReportWithReplayButton.GetComponentInChildren<Text>(true);
        buttonText.text = "REPORT + REPLAY";
        buttonText.resizeTextForBestFit = true;
        buttonText.resizeTextMaxSize = 28;

        // Between the text of the error and the buttons
        ReplayNote = Instantiate(ErrorText, ErrorText.transform.parent);
        ReplayNote.name = "ReplayNote";
        ReplayNote.fontSize = 18;
        ReplayNote.color = Color.white;
        ReplayNote.alignment = TextAnchor.MiddleCenter;
        ReplayNote.text = "A replay helps to find the cause of the error. It shows the squads of both players.\n" +
            "Player names are removed from it, but the report is public and posted from your GitHub account.";
        ReplayNote.rectTransform.anchorMin = Vector2.zero;
        ReplayNote.rectTransform.anchorMax = new Vector2(1, 0);
        ReplayNote.rectTransform.pivot = new Vector2(0.5f, 0);
        ReplayNote.rectTransform.anchoredPosition = new Vector2(0, 100);
        ReplayNote.rectTransform.sizeDelta = new Vector2(-20, 60);
        ErrorText.rectTransform.offsetMin += new Vector2(0, 60);
    }

    private void ShowButtons()
    {
        // There is no current replay in the main menu
        bool hasReplay = Global.ActiveScene == Global.Scene.Battle && File.Exists(ReplaysManager.FilePath);

        ReportButton.gameObject.SetActive(true);
        ReportWithReplayButton.gameObject.SetActive(hasReplay);
        ReplayNote.gameObject.SetActive(hasReplay);

        SetButtonPosition(ReportButton, hasReplay ? -300 : -150);
        SetButtonPosition(ReportWithReplayButton, 0);
        SetButtonPosition(CloseButton, hasReplay ? 300 : 150);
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

    private void Report(bool withReplay)
    {
        string body = $"What happened:\n\n\n\nVersion: {Global.CurrentVersion}\nFormat: {Telemetry.Format}\nOS: {SystemInfo.operatingSystem}\n\n" +
            $"```\n{Telemetry.Truncate(ErrorText.text, 1500)}\n```\n\n";

        Application.OpenURL(GetIssueLink(withReplay ? body + GetReplayText(body) : body));
    }

    /// <summary>
    /// Short replay is a part of the link, long replay is copied to clipboard to be pasted by the player
    /// </summary>
    private static string GetReplayText(string body)
    {
        string replay = ReplayReport.Create(ReplaysManager.FilePath);
        if (replay == null) return "Replay cannot be read\n";

        string replayText = $"Replay:\n```\n{replay}\n```\n";
        if (replayText.Length > MAX_REPLAY_TEXT_LENGTH) return "Please attach LastReplay.replay from the replays folder (it has names of the players).\n";
        if (IsLinkShort(GetIssueLink(body + replayText))) return replayText;

        GUIUtility.systemCopyBuffer = replayText;
        return "REPLAY IS COPIED: click here, select this line and press Ctrl+V to add it\n";
    }

    private static string GetIssueLink(string body)
    {
        return ISSUE_URL + Uri.EscapeDataString(body);
    }

    private static bool IsLinkShort(string link)
    {
        // Link is escaped again if GitHub asks the player to sign in
        return link.Length <= MAX_LINK_LENGTH && Uri.EscapeDataString(link).Length <= MAX_LINK_LENGTH;
    }

    private void CloseButtonEffect()
    {
        Instance.ErrorReportPanel.SetActive(false);
    }

    public static void ShowError(string errorText)
    {
        Instance.ShowButtons();
        Instance.ErrorReportPanel.SetActive(true);
        Instance.ErrorText.text = errorText;
    }
}
