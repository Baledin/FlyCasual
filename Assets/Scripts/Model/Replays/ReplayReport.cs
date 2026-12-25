using GameCommands;
using Players;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// Replay as a short text without names of the players, it can be sent in a GitHub issue
/// </summary>
public static class ReplayReport
{
    private const string PREFIX = "FCREPLAY:";
    private const string SUFFIX = ":END";
    // Reports are public, content of them is not trusted
    private const int MAX_REPLAY_LENGTH = 10 * 1024 * 1024;

    /// <summary>
    /// Returns null if there is no replay or it cannot be read
    /// </summary>
    public static string Create(string filePath)
    {
        try
        {
            if (!File.Exists(filePath)) return null;

            string[] lines = File.ReadAllLines(filePath).Where(n => !string.IsNullOrWhiteSpace(n)).Select(RemovePlayerNames).ToArray();
            return lines.Length == 0 ? null : PREFIX + Compress(string.Join("\n", lines)) + SUFFIX;
        }
        catch (Exception e)
        {
            // Player must be able to report the error in any case
            Debug.LogWarning("Replay is not added to the report: " + e.Message);
            return null;
        }
    }

    /// <summary>
    /// Finds a replay in a text of an issue, returns null if there is no valid replay
    /// </summary>
    public static string Extract(string text)
    {
        Match match = Regex.Match(text ?? "", PREFIX + @"([\w\-\s]+)" + SUFFIX);
        if (!match.Success) return null;

        try
        {
            return Decompress(Regex.Replace(match.Groups[1].Value, @"\s", ""));
        }
        catch (Exception e) when (e is FormatException || e is IOException || e is InvalidDataException)
        {
            return null;
        }
    }

    public static string RemovePlayerNames(string line)
    {
        JSONObject json = new JSONObject(line);
        if (!json.HasField("command") || json["command"].str != GameCommandTypes.SquadsSync.ToString()) return line;

        // Names are only in this command: nickname and title of the player, name of the squad
        JSONObject parameters = json["parameters"];
        bool isAi = typeof(GenericAiPlayer).IsAssignableFrom(Type.GetType(parameters["type"].str));
        string name = (isAi ? "AI " : "") + (parameters["player"].str == "Player1" ? "Player 1" : "Player 2");

        parameters.SetField("title", "Pilot");

        JSONObject squad = parameters["list"];
        squad.SetField("name", name);
        if (squad.HasField("PlayerInfo"))
        {
            squad["PlayerInfo"].SetField("NickName", name);
            squad["PlayerInfo"].SetField("Title", "Pilot");
        }

        return json.ToString();
    }

    private static string Compress(string text)
    {
        using MemoryStream result = new MemoryStream();
        using (GZipStream zip = new GZipStream(result, System.IO.Compression.CompressionLevel.Optimal))
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            zip.Write(bytes, 0, bytes.Length);
        }

        // Symbols that don't need to be escaped in a link
        return Convert.ToBase64String(result.ToArray()).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    private static string Decompress(string text)
    {
        string base64 = text.Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight((base64.Length + 3) / 4 * 4, '=');

        using GZipStream zip = new GZipStream(new MemoryStream(Convert.FromBase64String(base64)), CompressionMode.Decompress);
        using MemoryStream result = new MemoryStream();
        byte[] buffer = new byte[8192];
        int count;
        while ((count = zip.Read(buffer, 0, buffer.Length)) > 0)
        {
            result.Write(buffer, 0, count);
            if (result.Length > MAX_REPLAY_LENGTH) throw new InvalidDataException("Replay is too long");
        }

        return Encoding.UTF8.GetString(result.ToArray());
    }
}
