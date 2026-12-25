using System;
using System.Collections;
using System.Diagnostics;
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
    private Button PostButton;
    private Button CancelButton;
    private ReportForm Form;

    public static bool IsFormOpen => Instance != null && Instance.Form != null && Instance.Form.IsOpen;

    public void Awake()
    {
        // Main menu creates another GlobalUI each time it is opened, and that copy is destroyed when a battle is loaded.
        // Only the first one is always present.
        if (Instance == null) Instance = this;

        PostButton = CreateButton("PostButton", "POST ON GITHUB");
        CancelButton = CreateButton("CancelButton", "CANCEL");
        Form = new ReportForm(ErrorReportPanel.transform, ErrorText.font);

        OpenReplayLocationButton.onClick.AddListener(OpenReplayLocationButtonEffect);
        ReportButton.onClick.AddListener(() => StartCoroutine(CaptureAndShowForm()));
        CloseButton.onClick.AddListener(CloseButtonEffect);
        PostButton.onClick.AddListener(PostButtonEffect);
        CancelButton.onClick.AddListener(CloseButtonEffect);

        SetButtonPosition(ReportButton, -150);
        SetButtonPosition(CloseButton, 150);
        SetButtonPosition(PostButton, -150);
        SetButtonPosition(CancelButton, 150);
        SetFormMode(false);
    }

    private Button CreateButton(string name, string text)
    {
        Button button = Instantiate(ReportButton, ReportButton.transform.parent);
        button.name = name;
        Text buttonText = button.GetComponentInChildren<Text>(true);
        buttonText.text = text;
        buttonText.resizeTextForBestFit = true;
        buttonText.resizeTextMaxSize = 28;
        return button;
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

    private IEnumerator CaptureAndShowForm()
    {
        // Screenshot must show the game without this window
        ErrorReportPanel.SetActive(false);
        yield return ErrorScreenshot.Capture(ShowForm);
    }

    private void ShowForm(byte[] screenshot)
    {
        // There is no current game in the main menu
        bool isBattle = Global.ActiveScene == Global.Scene.Battle;
        string replay = isBattle ? ReplayReport.Create(ReplaysManager.FilePath) : null;

        ErrorReportPanel.SetActive(true);
        SetFormMode(true);
        CancelButton.GetComponentInChildren<Text>(true).text = "CANCEL";
        Form.Show(ErrorText.text, isBattle && Global.IsNetworkGame, replay, screenshot);
    }

    private void PostButtonEffect()
    {
        Form.OpenOnGitHub();
        CancelButton.GetComponentInChildren<Text>(true).text = "CLOSE";
    }

    private void SetFormMode(bool isForm)
    {
        if (!isForm) Form.Hide();
        ErrorText.gameObject.SetActive(!isForm);
        // The button is disabled in the scene
        ReportButton.gameObject.SetActive(!isForm);
        CloseButton.gameObject.SetActive(!isForm);
        PostButton.gameObject.SetActive(isForm);
        CancelButton.gameObject.SetActive(isForm);
    }

    private void CloseButtonEffect()
    {
        Instance.ErrorReportPanel.SetActive(false);
    }

    public static void ShowError(string errorText)
    {
        // Don't discard the report that is being written
        if (IsFormOpen) return;

        Instance.SetFormMode(false);
        Instance.ErrorReportPanel.SetActive(true);
        Instance.ErrorText.text = errorText;
    }
}
