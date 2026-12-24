using UnityEditor;
using UnityEngine;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.Rendering;

public class ShadowFrontierAndroidSetup
{
    [MenuItem("Shadow Frontier/Configure Android Build")]
    public static void ConfigureAndroid()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(
            BuildTargetGroup.Android,
            BuildTarget.Android
        );

        PlayerSettings.defaultInterfaceOrientation =
            UIOrientation.LandscapeLeft;

        PlayerSettings.SetScriptingBackend(
            NamedBuildTarget.Android,
            ScriptingImplementation.IL2CPP
        );

        PlayerSettings.Android.targetArchitectures =
            AndroidArchitecture.ARM64;

        PlayerSettings.SetUseDefaultGraphicsAPIs(
            BuildTarget.Android, false
        );

        PlayerSettings.SetGraphicsAPIs(
            BuildTarget.Android,
            new GraphicsDeviceType[]
            {
                GraphicsDeviceType.Vulkan,
                GraphicsDeviceType.OpenGLES3
            }
        );

        Debug.Log("SHADOW FRONTIER Android settings configured.");

        EditorUtility.DisplayDialog(
            "SHADOW FRONTIER",
            "Android landscape and ARM64 settings configured.",
            "OK"
        );
    }
}
