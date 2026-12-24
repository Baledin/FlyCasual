using GameModes;
using Players;
using SquadBuilderNS;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Global : MonoBehaviour
{

    public static Global Instance;

    private static bool isAlreadyInitialized;

    // For each release:
    // 1. Change CurrentVersion and CurrentVersionInt. Version in Player Settings is updated automatically by VersionSync.
    // 2. Build and publish the release.
    // 3. Only then change LatestVersion and LatestVersionInt in Remote Config (production): it tells players to update.
    public static string CurrentVersion = "2.5.20261220.02";
    public static int CurrentVersionInt = 102511002;  // literal(10) XwingVersion(25) MajorUpdate#(increments) MinorUpdate#(increments)
    public static int LatestVersionInt = 0;

    // Used for json exports, update when vendor version changes
    public static string CurrentXWAVersion = "50P-2.2";
    public static string CurrentAMGVersion = "2.8.0";

    public static SquadBuilder SquadBuilder { get; set; }

    void Awake()
    {
        if (!isAlreadyInitialized)
        {
            Instance = this;
            isAlreadyInitialized = true;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    void Update()
    {
        Tooltips.CheckTooltip();
    }

    public static void BattleIsReady()
    {
        if ((Roster.Player2 is Players.HotacAiPlayer) && (!Options.DontShowAiInfo))
        {
            MainMenu.ShowLoadingScreenNetworkContinue();
        }
        else
        {
            StartBattle();
        }
    }

    public static void StartBattle()
    {
        Telemetry.BattleStarted();

        SquadBuilder.Instance.Database.ClearData();
        LoadingScreen.NextSceneIsReady(Phases.StartPhases);
    }

    public static Scene ActiveScene
    {
        get
        {
            return SceneManager.GetActiveScene().name switch
            {
                "MainMenu" => Scene.MainMenu,
                "Battle" => Scene.Battle,
                _ => Scene.Undefined,
            };
        }
    }

    public enum Scene
    {
        Undefined,
        MainMenu,
        Battle
    }

    public static void ReturnToMainMenu()
    {
        Telemetry.BattleEnded(BattleResult.Left);

        Phases.EndGame();
        LoadingScreen.Show();
        SceneManager.LoadScene("MainMenu");
        LoadingScreen.NextSceneIsReady(delegate { });
    }

    public static void ShowAnotherPlayerDisconnected()
    {
        Telemetry.BattleEnded(BattleResult.OpponentLeft);
        UI.ShowGameResults(Roster.GetOpponent().NickName + " is disconnected");
    }

    public static void StartNetworkGame()
    {
        GameController.Initialize();
        ReplaysManager.TryInitialize(ReplaysMode.Write);

        GameMode.CurrentGameMode = new NetworkGame();
        SwitchToBattleScene();
    }

    public static void StartLocalGame()
    {
        GameMode.CurrentGameMode = new LocalGame();
        SwitchToBattleScene();
    }

    public static void SwitchToBattleScene()
    {
        LoadingScreen.Show();
        LoadBattleScene();
    }

    private static void LoadBattleScene()
    {
        SceneManager.LoadScene("Battle");
    }

    public static bool IsVsNetworkOpponent
    {
        get
        {
            return SquadBuilder.SquadLists[PlayerNo.Player2].PlayerType == typeof(NetworkOpponentPlayer);
        }
    }

    public static bool IsNetworkGame
    {
        get
        {
            return SquadBuilder.SquadLists[PlayerNo.Player2].PlayerType == typeof(NetworkOpponentPlayer)
                || SquadBuilder.SquadLists[PlayerNo.Player1].PlayerType == typeof(NetworkOpponentPlayer);
        }
    }

    public static PlayerNo MyPlayer
    {
        get
        {
            if (IsNetworkGame)
            {
                if (SquadBuilder.SquadLists[PlayerNo.Player2].PlayerType == typeof(NetworkOpponentPlayer)) return PlayerNo.Player1;
                if (SquadBuilder.SquadLists[PlayerNo.Player1].PlayerType == typeof(NetworkOpponentPlayer)) return PlayerNo.Player2;
            }

            return PlayerNo.Player1;
        }
    }

    public static bool IsVsAiGame
    {
        get
        {
            return SquadBuilder.SquadLists[PlayerNo.Player2].PlayerType.IsSubclassOf(typeof(GenericAiPlayer));
        }
    }

    public static void PrepareOnlineMatchLists(int playerInt, string playerName, string title, string avatar, string squadString)
    {
        PlayerNo playerNo = Tools.IntToPlayer(playerInt);
        SquadList squadList = SquadBuilder.SquadLists[playerNo];

        if (Network.IsServer)
        {
            squadList.PlayerType = (playerNo == PlayerNo.Player1) ? typeof(HumanPlayer) : typeof(NetworkOpponentPlayer);
        }
        else
        {
            squadList.PlayerType = (playerNo == PlayerNo.Player1) ? typeof(NetworkOpponentPlayer) : typeof(HumanPlayer);
        }

        SquadBuilder.SquadLists[playerNo].CreateSquadFromImportedJson(squadString);

        squadList.SavedConfiguration = SquadBuilder.SquadLists[playerNo].GetSquadInJson();

        JSONObject playerInfoJson = new();
        playerInfoJson.AddField("NickName", playerName);
        playerInfoJson.AddField("Title", title);
        playerInfoJson.AddField("Avatar", avatar);
        squadList.SavedConfiguration.AddField("PlayerInfo", playerInfoJson);
    }
}