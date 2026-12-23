using System;
using UnityEngine;

/// <summary>
/// Text of an issue about an error, and a link that opens GitHub with this text.
/// Sections are the same as in the template of bug reports (.github/ISSUE_TEMPLATE/bug_report.md).
/// </summary>
public class ErrorReport
{
    private const string ISSUE_URL = "https://github.com/Baledin/FlyCasual/issues/new";
    // GitHub fails to open longer links if the player is not signed in (tested: 6000 is opened, 7000 is not)
    private const int MAX_LINK_LENGTH = 6000;
    private const int MAX_TITLE_LENGTH = 100;
    private const int MAX_ERROR_LENGTH = 1500;
    private const int MAX_REPLAY_PREVIEW_LENGTH = 200;

    public const int MAX_DESCRIPTION_LENGTH = 2000;
    public const int MAX_STEPS_LENGTH = 1000;
    // Limit of GitHub is 65536 for the whole text of an issue
    public const int MAX_REPLAY_LENGTH = 60000;

    public string Error = "";
    public string Description = "";
    public string Steps = "";
    public bool IsOnlineGame;
    // Null if it is not included
    public string Replay;
    // Image cannot be a part of the link, null if it is not included
    public string ScreenshotFileName;

    public string Title => Telemetry.Truncate(Error.Trim().Split('\n')[0].Trim(), MAX_TITLE_LENGTH);

    public string GetText()
    {
        return GetText(Replay == null ? "" : "\n" + GetReplayText(Replay));
    }

    /// <summary>
    /// The same text, but only the beginning of the replay is shown
    /// </summary>
    public string GetPreview()
    {
        if (Replay == null || Replay.Length <= MAX_REPLAY_PREVIEW_LENGTH) return GetText();

        string shortReplay = $"{Replay.Substring(0, MAX_REPLAY_PREVIEW_LENGTH)}... ({Replay.Length} characters in total)";
        return GetText("\n" + GetReplayText(shortReplay));
    }

    public static string GetReplayText(string replay)
    {
        return $"Replay:\n```\n{replay}\n```\n";
    }

    /// <summary>
    /// Text that doesn't fit into the link must be pasted by the player, it is returned as textToCopy
    /// </summary>
    public string GetLink(out string textToCopy)
    {
        textToCopy = null;
        string link = CreateLink(GetText());
        if (IsShort(link)) return link;

        if (Replay != null)
        {
            link = CreateLink(GetText("\nREPLAY IS COPIED: select this line and press Ctrl+V to replace it\n"));
            if (IsShort(link))
            {
                textToCopy = GetReplayText(Replay);
                return link;
            }
        }

        textToCopy = GetText();
        return CreateLink("REPORT IS COPIED: select this line and press Ctrl+V to replace it\n");
    }

    private string GetText(string replayText)
    {
        string screenshot = ScreenshotFileName == null ? "Not included" : $"DRAG {ScreenshotFileName} HERE from the opened folder, then remove this line";

        return $"**Fly Casual Release Version**\n{Global.CurrentVersion}\n\n" +
            $"**Online Game Mode**\n{(IsOnlineGame ? "Yes" : "No")}\n\n" +
            $"**Describe the bug**\n{GetAnswer(Description)}\n\n" +
            $"**To Reproduce**\n{GetAnswer(Steps)}\n\n" +
            "**Expected behavior**\nThe game continues without an error.\n\n" +
            $"**Screenshots**\n{screenshot}\n\n" +
            $"**Platform/Device**\n - OS: {GetPlatform()}\n - Version: {SystemInfo.operatingSystem}\n\n" +
            $"**Additional context**\nFormat: {Telemetry.Format}\n```\n{Telemetry.Truncate(Error, MAX_ERROR_LENGTH).Trim()}\n```\n" +
            replayText;
    }

    private static string GetAnswer(string text)
    {
        return string.IsNullOrWhiteSpace(text) ? "Not described" : text.Trim();
    }

    private static string GetPlatform()
    {
        return Application.platform switch
        {
            RuntimePlatform.WindowsPlayer or RuntimePlatform.WindowsEditor => "Windows",
            RuntimePlatform.OSXPlayer or RuntimePlatform.OSXEditor => "Mac",
            RuntimePlatform.LinuxPlayer or RuntimePlatform.LinuxEditor => "Linux",
            _ => Application.platform.ToString()
        };
    }

    private string CreateLink(string text)
    {
        return $"{ISSUE_URL}?title={Uri.EscapeDataString(Title)}&body={Uri.EscapeDataString(text)}";
    }

    private static bool IsShort(string link)
    {
        // Link is escaped again if GitHub asks the player to sign in
        return Uri.EscapeDataString(link).Length <= MAX_LINK_LENGTH;
    }
}
