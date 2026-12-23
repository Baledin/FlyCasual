using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ErrorReporter : MonoBehaviour
{
    public static ErrorReporter Instance;
    public GameObject ErrorReportPanel;
    public Text ErrorText;
    public Button OpenReplayLocationButton;
    public Button ReportButton;
    public Button CloseButton;
    

    public void Awake()
    {
        Instance = this;
        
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
        string body = $"What happened:\n\n\n\nVersion: {Global.CurrentVersion}\nFormat: {Telemetry.Format}\nOS: {SystemInfo.operatingSystem}\n\n" +
            $"```\n{Telemetry.Truncate(ErrorText.text, 1500)}\n```\n\n" +
            "Optional: attach LastReplay.replay and LastReplay.log from the replays folder, they help to find the cause. They have names and squads of both players.\n";

        Application.OpenURL("https://github.com/Baledin/FlyCasual/issues/new?body=" + Uri.EscapeDataString(body));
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
