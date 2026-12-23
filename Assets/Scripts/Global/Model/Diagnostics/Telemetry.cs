using Analytics;
using GameCommands;
using GameModes;
using Players;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.Services.Analytics;
using UnityEngine;
using UnityEngine.CrashReportHandler;

/// <summary>
/// Everything that is sent to Unity Cloud: analytics events and context for crash reports.
/// Unity adds "clientVersion" from Player Settings, it can differ from the version of the game, so own parameter is used.
/// </summary>
public static class Telemetry
{
    // Full text is available in Cloud Diagnostics and in the local session log
    private const int MAX_EVENT_TEXT_LENGTH = 1000;
    private const int MAX_METADATA_LENGTH = 1000;

    public static string Format
    {
        get
        {
            if (Global.ActiveScene == Global.Scene.Battle)
            {
                try
                {
                    // Format of the squad that is really played, option can be different
                    return Global.SquadBuilder.SquadLists[PlayerNo.Player1].SavedConfiguration["ruleset"].str;
                }
                catch (NullReferenceException) { }
            }

            return Options.ListFormat.ToString();
        }
    }

    /// <summary>
    /// Who plays the battle: Network, HotSeat, vsAI or AIvsAI (GameMode.Name is only Local or Network)
    /// </summary>
    public static string BattleMode
    {
        get
        {
            if (GameMode.CurrentGameMode is NetworkGame) return "Network";

            int aiPlayers = Global.SquadBuilder.SquadLists.Squads.Values.Count(n => typeof(GenericAiPlayer).IsAssignableFrom(n.PlayerType));
            return aiPlayers switch
            {
                0 => "HotSeat",
                1 => "vsAI",
                _ => "AIvsAI"
            };
        }
    }

    public static void BattleStarted()
    {
        SetCrashMetadata("GameVersion", Global.CurrentVersion);
        SetCrashMetadata("Format", Format);
        SetCrashMetadata("Edition", Options.Edition);
        SetCrashMetadata("GameMode", BattleMode);

        Record(() => new BattleStartedEvent()
        {
            Edition = Editions.Edition.Current.Name,
            GameMode = BattleMode,
            Format = Format,
            GameVersion = Global.CurrentVersion,
            OSVersion = SystemInfo.operatingSystem
        });
    }

    public static void BattleEnded()
    {
        // Players often quit after a battle: an event that is not uploaded yet is sent only when the game is started again,
        // and is rejected as invalid if it is older than 30 days
        Record(() => new BattleEndedEvent(), uploadNow: true);
    }

    public static void GameError(string message, string stackTrace, LogType type)
    {
        Record(() => new GameErrorEvent()
        {
            Scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
            Pilot = Selection.ThisShip != null ? Selection.ThisShip.PilotInfo.PilotName : "None",
            Trigger = Triggers.CurrentTrigger != null ? Triggers.CurrentTrigger.Name : "None",
            Subphase = Phases.CurrentSubPhase != null ? Phases.CurrentSubPhase.GetType().ToString() : "None",
            Format = Format,
            GameVersion = Global.CurrentVersion,
            OSVersion = SystemInfo.operatingSystem,
            ErrorType = ToEventText(type == LogType.Exception ? message.Split(':')[0] : type.ToString()),
            ErrorMessage = ToEventText(message),
            ErrorSite = ToEventText(GetErrorSite(stackTrace)),
            ErrorStack = ToEventText(stackTrace)
        });
    }

    /// <summary>
    /// Crash reports are captured by Unity before the game is notified, so context has to be up to date all the time
    /// </summary>
    public static void UpdateCrashContext(GameCommand command)
    {
        SetCrashMetadata("Round", Phases.RoundCounter.ToString());
        SetCrashMetadata("Subphase", Phases.CurrentSubPhase?.GetType().ToString());
        SetCrashMetadata("Trigger", Triggers.CurrentTrigger?.Name);
        SetCrashMetadata("Pilot", Selection.ThisShip?.PilotInfo.PilotName);
        // Squads contain names of the players, they must not be sent
        SetCrashMetadata("LastCommand", command.Type == GameCommandTypes.SquadsSync ? command.Type.ToString() : command.ToString());
    }

    /// <summary>
    /// First method of the game in the stack trace: errors with the same message can be told apart by it
    /// </summary>
    public static string GetErrorSite(string stackTrace)
    {
        string site = (stackTrace ?? "").Split('\n').Select(n => n.Trim()).FirstOrDefault(n =>
            n.Length > 0
            && !n.StartsWith("UnityEngine.")
            && !n.StartsWith("System.")
            && !n.StartsWith("(wrapper")
            && !n.StartsWith("Rethrow as")
        );
        if (site == null) return "Unknown";

        int fileInfo = site.IndexOf(" (at ");
        return Truncate(fileInfo > 0 ? site.Substring(0, fileInfo) : site, 250);
    }

    private static void Record(Func<Unity.Services.Analytics.Event> createEvent, bool uploadNow = false)
    {
        // Debugging of a replay is not a real game
        if (ReplaysManager.Mode == ReplaysMode.Read) return;

        try
        {
            AnalyticsService.Instance.RecordEvent(createEvent());
            if (uploadNow) AnalyticsService.Instance.Flush();
        }
        catch (Exception e)
        {
            // Services are not available, it must not affect the game
            Debug.LogWarning("Analytics event is not recorded: " + e.Message);
        }
    }

    private static void SetCrashMetadata(string key, string value)
    {
        CrashReportHandler.SetUserMetadata(key, Truncate(value ?? "None", MAX_METADATA_LENGTH));
    }

    /// <summary>
    /// Analytics package (5.1.1) escapes line breaks and other control characters as "\U000A", it is not a valid JSON.
    /// Server rejects the whole batch of events because of it, and they are not shown even as invalid.
    /// </summary>
    public static string ToEventText(string text)
    {
        string singleLine = Regex.Replace((text ?? "").Trim(), @"\s*[\r\n]+\s*", " | ");
        return Truncate(Regex.Replace(singleLine, @"\p{Cc}", " "), MAX_EVENT_TEXT_LENGTH);
    }

    public static string Truncate(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text)) return "None";
        return text.Length > maxLength ? text.Substring(0, maxLength) : text;
    }
}
