using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ShadowFrontierCloudBuild
{
    public static void BuildAndroid()
    {
        ShadowFrontierSceneGenerator.GenerateAllScenes();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            throw new System.Exception("Could not switch Unity to the Android build target.");

        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.productName = "SHADOW FRONTIER";
        PlayerSettings.applicationIdentifier = "com.shadowfrontier.game";
        PlayerSettings.Android.minSdkVersion = Android最低SdkVersion();

        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length != 6)
            throw new System.Exception("Expected six enabled scenes, found " + scenes.Length);

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Build/SHADOW_FRONTIER.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.result + ", errors: " + report.summary.totalErrors);

        Debug.Log("SHADOW FRONTIER APK created: " + options.locationPathName);
    }

    private static Android最低SdkVersion Android最低SdkVersion()
    {
        return Android最低SdkVersion.AndroidApiLevel23;
    }
}