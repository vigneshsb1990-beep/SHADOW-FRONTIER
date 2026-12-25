using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

public static class ShadowFrontierCloudBuild
{
    private const string DefaultBuildPath = "Build/SHADOW_FRONTIER.apk";

    public static void BuildAndroid()
    {
        var activePipeline = ShadowFrontierURPSetup.EnsureConfigured();
        Debug.Log(
            "SHADOW FRONTIER active render pipeline: " +
            (activePipeline != null ? activePipeline.name : "None (Built-in fallback)"));

        // Build safety: never regenerate or overwrite scenes during an automated build.
        // Scene generation must be an explicit editor action after reviewing the current project.
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            throw new Exception("Could not switch Unity to the Android build target.");

        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.productName = "SHADOW FRONTIER";
        PlayerSettings.applicationIdentifier = "com.shadowfrontier.game";

        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length != 6)
            throw new Exception("Expected six enabled scenes, found " + scenes.Length);

        string outputPath = GetBuildPath();
        string outputDirectory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDirectory))
            Directory.CreateDirectory(outputDirectory);

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log(
            $"SHADOW FRONTIER build summary: result={summary.result}, " +
            $"time={summary.totalTime}, size={summary.totalSize} bytes, " +
            $"errors={summary.totalErrors}, warnings={summary.totalWarnings}");

        if (summary.result != BuildResult.Succeeded)
            throw new Exception("Android build failed: " + summary.result + ", errors: " + summary.totalErrors);

        Debug.Log("SHADOW FRONTIER APK created: " + options.locationPathName);
    }

    /// <summary>
    /// Pre-export hook for Unity Build Automation (UBA). Configures URP, generates
    /// all six starter scenes (preserving existing placeholders and hero import
    /// requirements), and applies Android Player Settings without invoking
    /// BuildPipeline.BuildPlayer, because UBA performs the player export itself.
    /// </summary>
    public static void PrepareForCloudBuild()
    {
        var activePipeline = ShadowFrontierURPSetup.EnsureConfigured();
        Debug.Log(
            "SHADOW FRONTIER active render pipeline: " +
            (activePipeline != null ? activePipeline.name : "None (Built-in fallback)"));

        // Build safety: never regenerate or overwrite scenes during an automated build.
        // Scene generation must be an explicit editor action after reviewing the current project.
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android &&
            !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            throw new Exception("Could not switch Unity to the Android build target.");

        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.productName = "SHADOW FRONTIER";
        PlayerSettings.applicationIdentifier = "com.shadowfrontier.game";

        AssetDatabase.SaveAssets();

        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length != 6)
            throw new Exception("Expected six enabled scenes, found " + scenes.Length);

        Debug.Log("SHADOW FRONTIER pre-export preparation complete for Unity Build Automation (6 enabled scenes).");
    }

    private static string GetBuildPath()
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "-buildPath" && !string.IsNullOrWhiteSpace(args[i + 1]))
                return args[i + 1];
        }

        return DefaultBuildPath;
    }
}