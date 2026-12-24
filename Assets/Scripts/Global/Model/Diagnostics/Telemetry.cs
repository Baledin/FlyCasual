using Analytics;
using GameCommands;
using GameModes;
using Players;
using System;
using System.Collections;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.Services.Analytics;
using UnityEngine;
using UnityEngine.CrashReportHandler;

/// <summary>
/// How a battle is ended, names are sent in "battleEnded" event
/// </summary>
public enum BattleResult
{
    Finished,
    Left,
    Restarted,
    OpponentLeft
}

/// <summary>
/// Everything that is sent to Unity Cloud: analytics events and context for crash reports.
/// Unity adds "clientVersion" from Player Settings, it can differ from the version of the game, so own parameter is used.
/// </summary>
public static class Telemetry
{
    // Full text is available in Cloud Diagnostics
    private const int MAX_EVENT_TEXT_LENGTH = 1000;
    private const int MAX_METADATA_LENGTH = 1000;

    // Time to finish uploading of events before the game is closed
    private const float EXIT_DELAY = 2f;

    private const string NO_BATTLE = "None";

    /// <summary>
    /// Id of the next battle that is received from the host of a network game, both players have the same one
    /// </summary>
    public static string SharedBattleId { private get; set; }

    // Random, connects events of the same battle
    private static string BattleId = NO_BATTLE;
    private static bool IsBattleInProgress;
    private static bool IsExitDelayed;
    private static float LastUploadTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        BattleId = NO_BATTLE;
        SharedBattleId = null;
        IsBattleInProgress = false;
        IsExitDelayed = false;
        LastUploadTime = float.NegativeInfinity;

        Application.wantsToQuit -= IsReadyToExit;
        Application.wantsToQuit += IsReadyToExit;

        // The editor doesn't ask before it stops the game.
        // Subscribed before analytics is initialized: the package saves events to disk when the game is closed,
        // so this event is not lost even if there is no time to upload it
        Application.quitting -= BattleLeft;
        Application.quitting += BattleLeft;
    }

    private static void BattleLeft()
    {
        BattleEnded(BattleResult.Left);
    }

    /// <summary>
    /// Exit is delayed only if something was uploaded just now. Second attempt to exit is never delayed.
    /// </summary>
    private static bool IsReadyToExit()
    {
        if (IsExitDelayed) return true;

        try
        {
            BattleLeft();

            float delay = LastUploadTime + EXIT_DELAY - Time.realtimeSinceStartup;
            if (delay <= 0) return true;

            Global.Instance.StartCoroutine(ExitAfterDelay(delay));
            IsExitDelayed = true;
            return false;
        }
        catch (Exception e)
        {
            // Player must always be able to exit
            Debug.LogWarning("Exit is not delayed: " + e.Message);
            return true;
        }
    }

    private static IEnumerator ExitAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Application.Quit();
    }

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

            int aiPlayers = Global.SquadBuilder.SquadLists.Squads.Values.Count(n => IsAi(n.PlayerType));
            return aiPlayers switch
            {
                0 => "HotSeat",
                1 => "vsAI",
                _ => "AIvsAI"
            };
        }
    }

    private static bool IsAi(Type playerType)
    {
        return typeof(GenericAiPlayer).IsAssignableFrom(playerType);
    }

    // Opponent in a network game is a human too
    private static string GetPlayerType(PlayerNo playerNo)
    {
        return IsAi(Global.SquadBuilder.SquadLists[playerNo].PlayerType) ? "AI" : "Human";
    }

    public static string GenerateBattleId()
    {
        return Guid.NewGuid().ToString("N");
    }

    public static void BattleStarted()
    {
        BattleId = SharedBattleId ?? GenerateBattleId();
        SharedBattleId = null;

        SetCrashMetadata("BattleId", BattleId);
        SetCrashMetadata("GameVersion", Global.CurrentVersion);
        SetCrashMetadata("Format", Format);
        SetCrashMetadata("Edition", Options.Edition);
        SetCrashMetadata("GameMode", BattleMode);

        Record(() => new BattleStartedEvent()
        {
            BattleId = BattleId,
            Edition = Editions.Edition.Current.Name,
            GameMode = BattleMode,
            Format = Format,
            GameVersion = Global.CurrentVersion,
            OSVersion = SystemInfo.operatingSystem
        });

        IsBattleInProgress = ReplaysManager.Mode == ReplaysMode.Write;
    }

    /// <summary>
    /// Called when a battle is finished, and when a player leaves or restarts it. Event is sent only once for each battle.
    /// </summary>
    /// <param name="winner">Null if it is a draw or the battle is not finished</param>
    public static void BattleEnded(BattleResult result, GenericPlayer winner = null)
    {
        if (IsBattleInProgress)
        {
            IsBattleInProgress = false;
            RecordBattleEnded(result, winner);
        }

        // Errors on the screen of results still belong to the battle, but later errors don't
        if (result == BattleResult.Left || result == BattleResult.Restarted)
        {
            BattleId = NO_BATTLE;
            SetCrashMetadata("BattleId", BattleId);
        }
    }

    private static void RecordBattleEnded(BattleResult result, GenericPlayer winner)
    {
        Record(() => new BattleEndedEvent()
        {
            BattleId = BattleId,
            Result = result.ToString(),
            // Names of players must not be sent
            Winner = winner?.PlayerNo.ToString() ?? (result == BattleResult.Finished ? "Draw" : "None"),
            Player1Type = GetPlayerType(PlayerNo.Player1),
            Player2Type = GetPlayerType(PlayerNo.Player2),
            GameMode = BattleMode,
            Format = Format,
            GameVersion = Global.CurrentVersion
        });
    }

    public static void GameError(string message, string stackTrace, LogType type)
    {
        Record(() => new GameErrorEvent()
        {
            BattleId = BattleId,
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

    /// <summary>
    /// Events are uploaded immediately: by default they are kept in memory for up to a minute and are lost if the game is killed.
    /// If the upload fails, the package saves them to disk and sends them later.
    /// </summary>
    private static void Record(Func<Unity.Services.Analytics.Event> createEvent)
    {
        // Debugging of a replay is not a real game
        if (ReplaysManager.Mode == ReplaysMode.Read) return;

        try
        {
            AnalyticsService.Instance.RecordEvent(createEvent());
            AnalyticsService.Instance.Flush();
            LastUploadTime = Time.realtimeSinceStartup;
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
