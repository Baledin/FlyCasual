using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// Timestamped text log of a single battle, stored next to its replay file
/// </summary>
public static class SessionLog
{
    private const long MAX_LENGTH = 10 * 1024 * 1024;
    private static readonly Regex RichTextTags = new Regex("</?(b|color)(=[^>]*)?>");

    private static StreamWriter Writer;
    private static long Length;
    private static string LastShipsState;

    public static void Start(string filePath)
    {
        Stop();

        // Other processes can read the log, but only this one can write to it or move it
        Writer = new StreamWriter(new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read)) { AutoFlush = true };
        Length = 0;
        LastShipsState = null;

        Write("SESSION", $"Fly Casual {Global.CurrentVersion}, Unity {Application.unityVersion}, {SystemInfo.operatingSystem}, {SystemInfo.graphicsDeviceName}");
    }

    public static void Stop()
    {
        Writer?.Dispose();
        Writer = null;
    }

    /// <summary>
    /// States of a game and of its replay can be compared to find where they went different ways
    /// </summary>
    public static void WriteShipsState()
    {
        if (Writer == null || Phases.CurrentSubPhase == null) return;

        try
        {
            string state = $"First player: {Phases.PlayerWithInitiative}" + string.Concat(Roster.AllUnits.Values.OrderBy(n => n.ShipId).Select(n =>
                $"; {n.PilotInfo.PilotName} (ID {n.ShipId}) hull {n.State.HullCurrent} shields {n.State.ShieldsCurrent} position {n.GetPosition():F2} angle {n.GetAngles().y:F0}" +
                $" tokens [{string.Join(", ", n.Tokens.GetAllTokens().Select(t => t.Name))}]"
            ));

            if (state == LastShipsState) return;
            LastShipsState = state;
            Write("STATE", state);
        }
        catch (Exception e)
        {
            // Unusual state of the game must not become an error because of the log
            Write("STATE", "Cannot be recorded: " + e.Message);
        }
    }

    public static void Write(string category, string text)
    {
        if (Writer == null) return;

        try
        {
            string line = $"{DateTime.Now:HH:mm:ss.fff} [{category}] {RichTextTags.Replace(text, "").Trim()}";
            Writer.WriteLine(line);
            Length += line.Length;

            if (Length > MAX_LENGTH)
            {
                Writer.WriteLine("Log is too long, the rest is not recorded");
                Stop();
            }
        }
        catch (IOException)
        {
            // Logging must never break the game (disk is full, etc.)
            Writer = null;
        }
    }
}
