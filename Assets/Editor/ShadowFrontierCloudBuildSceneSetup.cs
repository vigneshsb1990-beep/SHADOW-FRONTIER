using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

/// <summary>
/// Ensures the project's generated scenes exist and are enabled before
/// Unity Cloud Build exports the Android player.
/// </summary>
public sealed class ShadowFrontierCloudBuildSceneSetup : IPreprocessBuildWithReport
{
    public int callbackOrder => -10000;

    public void OnPreprocessBuild(BuildReport report)
    {
        ShadowFrontierSceneGenerator.GenerateAllScenes();

        if (EditorBuildSettings.scenes == null ||
            EditorBuildSettings.scenes.Length == 0)
        {
            throw new BuildFailedException(
                "SHADOW FRONTIER scene setup did not register any build scenes.");
        }
    }
}
