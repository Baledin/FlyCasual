using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Copies version from Global to Player Settings when scripts are compiled and before each build.
/// Unity uses it as the version of the application, and as "clientVersion" in analytics.
/// </summary>
public class VersionSync : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        UpdatePlayerSettings();
    }

    [InitializeOnLoadMethod]
    private static void OnScriptsLoaded()
    {
        // Settings must not be saved while scripts are still being loaded
        EditorApplication.delayCall += UpdatePlayerSettings;
    }

    private static void UpdatePlayerSettings()
    {
        if (PlayerSettings.bundleVersion == Global.CurrentVersion
            && PlayerSettings.macOS.buildNumber == Global.CurrentVersion
            && PlayerSettings.Android.bundleVersionCode == Global.CurrentVersionInt) return;

        PlayerSettings.bundleVersion = Global.CurrentVersion;
        PlayerSettings.macOS.buildNumber = Global.CurrentVersion;
        // Must be a number. Android doesn't install an update if its number is lower than the installed one.
        PlayerSettings.Android.bundleVersionCode = Global.CurrentVersionInt;

        Debug.Log($"Version in Player Settings is changed to {Global.CurrentVersion} ({Global.CurrentVersionInt})");
        AssetDatabase.SaveAssets();
    }
}
