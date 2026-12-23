using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Form to describe an error and to see the report before it is opened on GitHub
/// </summary>
public class ReportForm
{
    private const int MARGIN = 20;
    private const int PREVIEW_TOP = 344;
    private const int SCREENSHOT_WIDTH = 320;
    private const int SCREENSHOT_MAX_HEIGHT = 230;
    private const string PUBLIC_NOTE = "The report is public. Nothing is posted until you press the submit button on GitHub.";

    private readonly GameObject Panel;
    private readonly Font Font;
    private readonly InputField DescriptionInput;
    private readonly InputField StepsInput;
    private readonly Toggle ReplayToggle;
    private readonly Text ReplayLabel;
    private readonly Toggle ScreenshotToggle;
    private readonly Text ScreenshotLabel;
    private readonly RawImage ScreenshotPreview;
    private readonly ScrollRect PreviewScroll;
    private readonly Text PreviewText;
    private readonly Text NoteText;

    private readonly ErrorReport Report = new ErrorReport();
    private string Replay;
    private byte[] Screenshot;

    public bool IsOpen => Panel.activeInHierarchy;

    public ReportForm(Transform parent, Font font)
    {
        Font = font;

        Panel = new GameObject("ReportForm", typeof(RectTransform));
        Panel.transform.SetParent(parent, false);
        RectTransform panelRect = (RectTransform)Panel.transform;
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        // Title is above the form, buttons are below
        panelRect.offsetMin = new Vector2(MARGIN, 100);
        panelRect.offsetMax = new Vector2(-MARGIN, -130);

        CreateText("DescriptionLabel", "What happened?", 22, 0, 28);
        DescriptionInput = CreateInput("DescriptionInput", "Example: the game stopped after Barrel Roll", 30, 84, ErrorReport.MAX_DESCRIPTION_LENGTH);
        CreateText("StepsLabel", "What did you do before the error?", 22, 120, 28);
        StepsInput = CreateInput("StepsInput", "Example: 1. Moved the first ship  2. Selected Barrel Roll", 150, 84, ErrorReport.MAX_STEPS_LENGTH);
        ReplayToggle = CreateToggle("ReplayToggle", 242, 32, out ReplayLabel);
        ScreenshotToggle = CreateToggle("ScreenshotToggle", 276, 32, out ScreenshotLabel);
        CreateText("PreviewLabel", "Your report:", 22, 314, 28);
        PreviewScroll = CreatePreview(PREVIEW_TOP, 45, out PreviewText);
        ScreenshotPreview = CreateScreenshotPreview();

        NoteText = CreateText("Note", PUBLIC_NOTE, 18, 0, 40);
        NoteText.alignment = TextAnchor.MiddleCenter;
        NoteText.rectTransform.anchorMin = Vector2.zero;
        NoteText.rectTransform.anchorMax = new Vector2(1, 0);
        NoteText.rectTransform.pivot = new Vector2(0.5f, 0);
        NoteText.rectTransform.anchoredPosition = Vector2.zero;

        AddInputListeners(DescriptionInput, () => Report.Description, text => Report.Description = text);
        AddInputListeners(StepsInput, () => Report.Steps, text => Report.Steps = text);
        ReplayToggle.onValueChanged.AddListener(delegate { UpdatePreview(); });
        ScreenshotToggle.onValueChanged.AddListener(delegate { UpdatePreview(); });

        Panel.SetActive(false);
    }

    public void Show(string error, bool isOnlineGame, string replay, byte[] screenshot)
    {
        bool isTooLong = replay != null && replay.Length > ErrorReport.MAX_REPLAY_LENGTH;
        Report.Error = error;
        Report.IsOnlineGame = isOnlineGame;
        Replay = isTooLong ? null : replay;
        // The folder with the screenshot cannot be opened on a phone
        Screenshot = Application.isMobilePlatform ? null : screenshot;

        DescriptionInput.text = "";
        StepsInput.text = "";
        // Replay and screenshot show squads of both players, so they are added only if the player chooses it
        SetToggle(ReplayToggle, ReplayLabel, Replay != null,
            "Include replay: it helps to find the cause. Shows squads of both players, names are removed.",
            isTooLong ? "Replay of this game is too long to be included" : "There is no replay to include");
        SetToggle(ScreenshotToggle, ScreenshotLabel, Screenshot != null,
            "Include screenshot: names are removed. You will need to drag the file to GitHub.",
            "There is no screenshot to include");
        if (Screenshot != null) ShowScreenshot();

        Panel.SetActive(true);
        UpdatePreview();
        PreviewScroll.verticalNormalizedPosition = 1;
        DescriptionInput.ActivateInputField();
    }

    public void Hide()
    {
        Panel.SetActive(false);
    }

    public void OpenOnGitHub()
    {
        string link = Report.GetLink(out string textToCopy);
        if (textToCopy != null) GUIUtility.systemCopyBuffer = textToCopy;
        Application.OpenURL(link);
        // The folder is opened last to be over the browser
        if (Report.ScreenshotFileName != null) ErrorScreenshot.SaveAndShow(Screenshot);

        NoteText.text = "The report is opened in your browser. Check it and submit it there.";
        if (textToCopy != null) NoteText.text += "\nIt is too long for a link, so a part of it is copied: paste it on GitHub with Ctrl+V.";
        else if (Report.ScreenshotFileName != null) NoteText.text += $"\nDrag {Report.ScreenshotFileName} from the opened folder to the text on GitHub.";
    }

    private void AddInputListeners(InputField input, Func<string> getText, Action<string> setText)
    {
        input.onValueChanged.AddListener(text =>
        {
            if (input.wasCanceled) return;
            setText(text);
            UpdatePreview();
        });
        // Input field discards the text if Escape is pressed
        input.onEndEdit.AddListener(delegate { if (input.wasCanceled) input.SetTextWithoutNotify(getText()); });
    }

    private static void SetToggle(Toggle toggle, Text label, bool isAvailable, string text, string unavailableText)
    {
        toggle.isOn = false;
        toggle.interactable = isAvailable;
        label.color = isAvailable ? Color.white : Color.gray;
        label.text = isAvailable ? text : unavailableText;
    }

    private void ShowScreenshot()
    {
        Texture2D texture = (Texture2D)ScreenshotPreview.texture;
        texture.LoadImage(Screenshot);
        float scale = Mathf.Min((float)SCREENSHOT_WIDTH / texture.width, (float)SCREENSHOT_MAX_HEIGHT / texture.height);
        ScreenshotPreview.rectTransform.sizeDelta = new Vector2(texture.width, texture.height) * scale;
    }

    private void UpdatePreview()
    {
        Report.Replay = ReplayToggle.isOn ? Replay : null;
        Report.ScreenshotFileName = ScreenshotToggle.isOn ? ErrorScreenshot.FILE_NAME : null;

        PreviewText.text = $"Title: {Report.Title}\n\n{Report.GetPreview()}";
        ScreenshotPreview.gameObject.SetActive(ScreenshotToggle.isOn);
        ((RectTransform)PreviewScroll.transform).offsetMax = new Vector2(ScreenshotToggle.isOn ? -SCREENSHOT_WIDTH - 10 : 0, -PREVIEW_TOP);
        NoteText.text = PUBLIC_NOTE;
    }

    private RawImage CreateScreenshotPreview()
    {
        RawImage image = new GameObject("ScreenshotPreview", typeof(RectTransform)).AddComponent<RawImage>();
        image.transform.SetParent(Panel.transform, false);
        image.texture = new Texture2D(2, 2);
        image.rectTransform.anchorMin = image.rectTransform.anchorMax = image.rectTransform.pivot = Vector2.one;
        image.rectTransform.anchoredPosition = new Vector2(0, -PREVIEW_TOP);
        return image;
    }

    private Text CreateText(string name, string content, int fontSize, float top, float height)
    {
        Text text = new GameObject(name, typeof(RectTransform)).AddComponent<Text>();
        text.transform.SetParent(Panel.transform, false);
        SetStyle(text, fontSize, Color.white);
        text.alignment = TextAnchor.MiddleLeft;
        text.text = content;
        SetRow(text.rectTransform, top, height);
        return text;
    }

    private InputField CreateInput(string name, string example, float top, float height, int maxLength)
    {
        InputField input = DefaultControls.CreateInputField(new DefaultControls.Resources()).GetComponent<InputField>();
        input.name = name;
        input.transform.SetParent(Panel.transform, false);
        SetRow((RectTransform)input.transform, top, height);
        input.lineType = InputField.LineType.MultiLineNewline;
        input.characterLimit = maxLength;
        SetStyle(input.textComponent, 20, Color.black);
        SetStyle((Text)input.placeholder, 20, Color.gray);
        ((Text)input.placeholder).text = example;
        return input;
    }

    private Toggle CreateToggle(string name, float top, float height, out Text label)
    {
        Toggle toggle = DefaultControls.CreateToggle(new DefaultControls.Resources()).GetComponent<Toggle>();
        toggle.name = name;
        toggle.transform.SetParent(Panel.transform, false);
        SetRow((RectTransform)toggle.transform, top, height);

        RectTransform box = toggle.targetGraphic.rectTransform;
        box.anchorMin = box.anchorMax = box.pivot = new Vector2(0, 0.5f);
        box.anchoredPosition = Vector2.zero;
        box.sizeDelta = new Vector2(28, 28);

        toggle.graphic.color = new Color(0, 0.5f, 0);
        toggle.graphic.rectTransform.sizeDelta = new Vector2(18, 18);

        label = toggle.GetComponentInChildren<Text>();
        SetStyle(label, 20, Color.white);
        label.alignment = TextAnchor.MiddleLeft;
        label.rectTransform.offsetMin = new Vector2(40, 0);
        label.rectTransform.offsetMax = Vector2.zero;

        toggle.isOn = false;
        return toggle;
    }

    private ScrollRect CreatePreview(float top, float bottom, out Text text)
    {
        ScrollRect scroll = DefaultControls.CreateScrollView(new DefaultControls.Resources()).GetComponent<ScrollRect>();
        scroll.name = "Preview";
        scroll.transform.SetParent(Panel.transform, false);
        RectTransform rect = (RectTransform)scroll.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(0, bottom);
        rect.offsetMax = new Vector2(0, -top);
        scroll.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);

        scroll.horizontal = false;
        scroll.horizontalScrollbar.gameObject.SetActive(false);
        scroll.horizontalScrollbar = null;
        scroll.verticalScrollbar.GetComponent<Image>().color = new Color(1, 1, 1, 0.2f);
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30;

        text = scroll.content.gameObject.AddComponent<Text>();
        SetStyle(text, 18, Color.white);
        scroll.content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content.offsetMin = new Vector2(10, scroll.content.offsetMin.y);
        scroll.content.offsetMax = new Vector2(-10, 0);
        return scroll;
    }

    private void SetStyle(Text text, int fontSize, Color color)
    {
        text.font = Font;
        text.fontSize = fontSize;
        text.color = color;
        // Text of the player and of the error is shown as is
        text.supportRichText = false;
    }

    private static void SetRow(RectTransform rect, float top, float height)
    {
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 1);
        rect.anchoredPosition = new Vector2(0, -top);
        rect.sizeDelta = new Vector2(0, height);
    }
}
