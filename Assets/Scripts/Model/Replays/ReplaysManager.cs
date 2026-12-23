using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using Editions;
using System.IO;
using GameCommands;

public enum ReplaysMode
{
    Write,
    Read
}

public static class ReplaysManager
{
    private const int MAX_ARCHIVED_REPLAYS = 20;
    private const int MIN_COMMANDS_TO_ARCHIVE = 7; // Squads, damage decks and initiative are always present
    private static readonly Regex ArchivedReplayName = new Regex(@"^\d{4}-\d{2}-\d{2}_\d{6}$");

    public static ReplaysMode Mode { get; private set; }
    public static bool IsLoading { get; private set; }
    public static string FilePath { get; private set; }

    public static string DirectoryPath => Application.persistentDataPath + "/" + Edition.Current.Name + "/Replays";
    private static string LastReplayPath => DirectoryPath + "/LastReplay.replay";

    public static bool TryInitialize(ReplaysMode mode, string filePath = null)
    {
        // Restart of a replay plays the same file again
        if (mode == ReplaysMode.Read) FilePath = filePath ?? (Mode == ReplaysMode.Read ? FilePath : null) ?? LastReplayPath;
        else FilePath = LastReplayPath;

        Mode = mode;

        Phases.CurrentSubPhase = null;
        Phases.RoundCounter = 0;

        Directory.CreateDirectory(DirectoryPath);

        if (Mode == ReplaysMode.Write)
        {
            ReplayController.Hide();
            StartRecording();
            return true;
        }
        else // if (Mode == ReplaysMode.Read)
        {
            return TryLoad();
        }
    }

    private static void StartRecording()
    {
        SessionLog.Stop();

        try
        {
            ArchiveLastReplay();
            SessionLog.Start(Path.ChangeExtension(FilePath, ".log"));
            File.WriteAllText(FilePath, GenerateHeader() + "\n");
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            // Files are used by another instance of the game
            DebugManager.DebugNetworkSingleDevice = true;
        }
    }

    private static string GenerateHeader()
    {
        JSONObject header = new JSONObject();
        header.AddField("version", Global.CurrentVersion);
        header.AddField("format", Telemetry.Format);
        header.AddField("os", SystemInfo.operatingSystem);
        header.AddField("started", DateTime.Now.ToString("s"));

        JSONObject line = new JSONObject();
        line.AddField("header", header);
        return line.ToString();
    }

    private static void ArchiveLastReplay()
    {
        string logPath = Path.ChangeExtension(LastReplayPath, ".log");

        if (File.Exists(LastReplayPath) && File.ReadLines(LastReplayPath).Count() > MIN_COMMANDS_TO_ARCHIVE)
        {
            string archivePath = $"{DirectoryPath}/{File.GetLastWriteTime(LastReplayPath):yyyy-MM-dd_HHmmss}";

            // Log goes first: it is locked if another instance of the game is recording now
            if (File.Exists(logPath))
            {
                File.Delete(archivePath + ".log");
                File.Move(logPath, archivePath + ".log");
            }
            File.Delete(archivePath + ".replay");
            File.Move(LastReplayPath, archivePath + ".replay");
        }

        // Files with other names were added by the player and are never removed
        foreach (string oldReplay in Directory.GetFiles(DirectoryPath, "*.replay")
            .Where(n => ArchivedReplayName.IsMatch(Path.GetFileNameWithoutExtension(n)))
            .OrderByDescending(n => n)
            .Skip(MAX_ARCHIVED_REPLAYS))
        {
            File.Delete(oldReplay);
            File.Delete(Path.ChangeExtension(oldReplay, ".log"));
        }
    }

    private static bool TryLoad()
    {
        if (!File.Exists(FilePath))
        {
            Messages.ShowError("Replay file is not present");
            return false;
        }

        try
        {
            // Log of the original game must not be overwritten
            SessionLog.Start(DirectoryPath + "/ReplayRun.log");
            SessionLog.Write("REPLAY", FilePath);
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            Debug.LogWarning("Log of the replay is not recorded: " + e.Message);
        }

        IsLoading = true;
        int lineNumber = 0;
        try
        {
            foreach (string line in File.ReadLines(FilePath))
            {
                lineNumber++;
                if (string.IsNullOrWhiteSpace(line)) continue;

                JSONObject json = new JSONObject(line);
                if (json.HasField("header")) continue;

                GameController.SendCommand(GameController.GenerateGameCommand(line));
            }

            // Content of the squad builder depends on edition
            JSONObject squad = GameController.GetCommand().Parameters["list"];
            MainMenu.SetEdition(Options.GetFormatAsLegality(squad["ruleset"].str));
        }
        catch (Exception e)
        {
            Debug.LogWarning(e);
            Messages.ShowError($"Replay file is corrupted (line {lineNumber})");
            GameController.Initialize();
            return false;
        }
        finally
        {
            IsLoading = false;
        }

        ReplayController.Show(GameController.CommandsReceived.Count);
        return true;
    }

    public static List<string> GetReplayFiles()
    {
        Directory.CreateDirectory(DirectoryPath);
        return Directory.GetFiles(DirectoryPath, "*.replay").OrderByDescending(n => File.GetLastWriteTime(n)).ToList();
    }

    /// <summary>
    /// Saves a replay from a text of a bug report, returns null if the text has no replay
    /// </summary>
    public static string SaveReportedReplay(string reportText)
    {
        string replay = ReplayReport.Extract(reportText);
        if (replay == null) return null;

        Directory.CreateDirectory(DirectoryPath);
        string filePath = $"{DirectoryPath}/Report_{DateTime.Now:yyyy-MM-dd_HHmmss}.replay";
        File.WriteAllText(filePath, replay + "\n");
        return filePath;
    }

    public static string GetDescription(string filePath)
    {
        try
        {
            JSONObject json = new JSONObject(File.ReadLines(filePath).First());
            if (!json.HasField("header")) return "";

            JSONObject header = json["header"];
            return $"{header["version"].str}, {header["format"].str}, {header["os"].str}";
        }
        catch (Exception)
        {
            return "(cannot be read)";
        }
    }

    public static void RecordCommand(GameCommand command)
    {
        if (ShouldBeRecorded(command))
        {
            try
            {
                File.AppendAllText(FilePath, command.ToString() + "\n");
            }
            catch (Exception)
            {
                DebugManager.DebugNetworkSingleDevice = true;
            }
        }
    }

    public static bool ShouldBeRecorded(GameCommand command)
    {
        if (DebugManager.DebugNetworkSingleDevice) return false;

        bool result = true;

        switch (command.Type)
        {
            case GameCommandTypes.PressSkip:
                if (command.SubPhase == typeof(SubPhases.ObstaclesPlacementSubPhase)) result = false;
                break;
            default:
                break;
        }

        return result;
    }

    public static void ExecuteWithDelay(Action callback, int seconds = 1)
    {
        if (Mode == ReplaysMode.Write)
        {
            callback();
        }
        else
        {
            GameManagerScript.Wait(seconds, delegate { callback(); });
        }
    }
}
