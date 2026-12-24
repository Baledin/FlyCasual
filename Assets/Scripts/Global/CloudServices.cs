using System;
using System.Threading.Tasks;
using Unity.Services.Analytics;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using Unity.Services.RemoteConfig;
using UnityEngine;

public class CloudServices : MonoBehaviour
{
    private const string environmentIdDev = "1630a476-212c-45b9-add1-924ac00d114b";
    private const string environmentIdProd = "76391cb2-067a-4633-9c0c-938aeec9d376";

    // True in the editor and if "Development Build" is enabled in Build Settings.
    // Environment selected in Project Settings is ignored.
    private static bool IsDevelopmentEnvironment => Debug.isDebugBuild;

    public struct UserAttributes { }

    public struct AppAttributes
    {
        public string LatestVersion;
        public int LatestVersionInt;
        public string UpdateLink;
    }

    private async void Awake()
    {
        try
        {
            await InitializeUnityServices();
            // Analytics service doesn't exist until initialization is finished
            if (UnityServices.State == ServicesInitializationState.Initialized) AnalyticsService.Instance.StartDataCollection();
            await AuthenticateUnityServices();
            await InitializeRemoteConfigAsync();
        }
        catch (Exception e)
        {
            // The game can be played offline: warnings are not shown to the player
            Debug.LogWarning("Online services are not available: " + e.Message);
        }
    }

    async Task InitializeUnityServices()
    {
        if (UnityServices.State == ServicesInitializationState.Uninitialized)
        {
            InitializationOptions options = new InitializationOptions().SetEnvironmentName(IsDevelopmentEnvironment ? "development" : "production");
            await UnityServices.InitializeAsync(options);
        }
    }

    async Task InitializeRemoteConfigAsync()
    {
        if (RemoteConfigService.Instance.requestStatus == ConfigRequestStatus.None)
        {
            RemoteConfigService.Instance.SetEnvironmentID(IsDevelopmentEnvironment ? environmentIdDev : environmentIdProd);
            await RemoteConfigService.Instance.FetchConfigsAsync(new UserAttributes(), new AppAttributes());
        }
    }

    async Task AuthenticateUnityServices()
    {
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }
}

namespace Analytics
{
    public class BattleStartedEvent : Unity.Services.Analytics.Event
    {
        public string BattleId { set { SetParameter("BattleId", value); } }
        public string Edition { set { SetParameter("Edition", value); } }
        public string GameMode { set { SetParameter("GameMode", value); } }
        public string Format { set { SetParameter("Format", value); } }
        public string GameVersion { set { SetParameter("GameVersion", value); } }
        public string OSVersion { set { SetParameter("osVersion", value); } }

        public BattleStartedEvent() : base("battleStarted") { }        
    }

    public class BattleEndedEvent : Unity.Services.Analytics.Event
    {
        public string BattleId { set { SetParameter("BattleId", value); } }
        public string Result { set { SetParameter("Result", value); } }
        public string Winner { set { SetParameter("Winner", value); } }
        public string Player1Type { set { SetParameter("Player1Type", value); } }
        public string Player2Type { set { SetParameter("Player2Type", value); } }
        public string GameMode { set { SetParameter("GameMode", value); } }
        public string Format { set { SetParameter("Format", value); } }
        public string GameVersion { set { SetParameter("GameVersion", value); } }

        public BattleEndedEvent() : base("battleEnded") { }
    }

    public class GameErrorEvent : Unity.Services.Analytics.Event
    {
        public string BattleId { set { SetParameter("BattleId", value); } }
        public string Scene { set { SetParameter("Scene", value); } }
        public string Pilot { set { SetParameter("Pilot", value); } }
        public string Trigger { set { SetParameter("Trigger", value); } }
        public string Subphase { set { SetParameter("Subphase", value); } }
        public string Format { set { SetParameter("Format", value); } }
        public string GameVersion { set { SetParameter("GameVersion", value); } }
        public string OSVersion { set { SetParameter("osVersion", value); } }
        public string ErrorType { set { SetParameter("ErrorType", value); } }
        public string ErrorMessage { set { SetParameter("ErrorMessage", value); } }
        public string ErrorSite { set { SetParameter("ErrorSite", value); } }
        public string ErrorStack { set { SetParameter("ErrorStack", value); } }

        public GameErrorEvent() : base("gameError") { }
    }
}