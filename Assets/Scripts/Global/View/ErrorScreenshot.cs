using Players;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Screenshot without names of the players
/// </summary>
public static class ErrorScreenshot
{
    public const string FILE_NAME = "Screenshot.jpg";
    private const int JPG_QUALITY = 85;

    // The only file there is the last screenshot
    private static string DirectoryPath => Application.persistentDataPath + "/Bug Report";

    /// <summary>
    /// Returns null to callback if the screenshot cannot be created
    /// </summary>
    public static IEnumerator Capture(Action<byte[]> callback)
    {
        Dictionary<Text, string> changedTexts = new Dictionary<Text, string>();
        bool areNamesHidden = TryRun(() => HideNames(changedTexts));

        yield return new WaitForEndOfFrame();

        byte[] image = null;
        if (areNamesHidden) TryRun(() => image = CreateImage());
        foreach (KeyValuePair<Text, string> changedText in changedTexts)
        {
            if (changedText.Key != null) changedText.Key.text = changedText.Value;
        }

        callback(image);
    }

    /// <summary>
    /// Saves the screenshot and opens its folder, so the player can drag it to the browser
    /// </summary>
    public static void SaveAndShow(byte[] image)
    {
        TryRun(() =>
        {
            Directory.CreateDirectory(DirectoryPath);
            File.WriteAllBytes($"{DirectoryPath}/{FILE_NAME}", image);
            Application.OpenURL(new Uri(DirectoryPath).AbsoluteUri);
        });
    }

    private static byte[] CreateImage()
    {
        Texture2D texture = ScreenCapture.CaptureScreenshotAsTexture();
        byte[] image = texture.EncodeToJPG(JPG_QUALITY);
        UnityEngine.Object.Destroy(texture);
        return image;
    }

    private static void HideNames(Dictionary<Text, string> changedTexts)
    {
        List<(string Name, string Replacement)> names = GetNames();
        foreach (Text text in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
        {
            string newText = ReplaceNames(text.text, names);
            if (newText == text.text) continue;

            changedTexts.Add(text, text.text);
            text.text = newText;
        }
    }

    private static List<(string Name, string Replacement)> GetNames()
    {
        List<(string Name, string Replacement)> names = new List<(string, string)>();
        foreach (GenericPlayer player in Roster.Players)
        {
            string replacement = (player is GenericAiPlayer ? "AI " : "") + (player.PlayerNo == PlayerNo.Player1 ? "Player 1" : "Player 2");
            names.Add((player.NickName, replacement));
            names.Add((player.Title, "Pilot"));
        }
        names.Add((Options.NickName, "Player 1"));

        // Longer names go first, because they can contain the other names
        return names.Where(n => !string.IsNullOrWhiteSpace(n.Name)).OrderByDescending(n => n.Name.Length).ToList();
    }

    public static string ReplaceNames(string text, List<(string Name, string Replacement)> names)
    {
        if (string.IsNullOrEmpty(text)) return text;

        foreach ((string name, string replacement) in names)
        {
            text = Regex.Replace(text, $@"(?<!\w){Regex.Escape(name.Trim())}(?!\w)", replacement, RegexOptions.IgnoreCase);
        }
        return text;
    }

    private static bool TryRun(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception e)
        {
            // Player must be able to report the error in any case
            Debug.LogWarning("Screenshot is not added to the report: " + e.Message);
            return false;
        }
    }
}
