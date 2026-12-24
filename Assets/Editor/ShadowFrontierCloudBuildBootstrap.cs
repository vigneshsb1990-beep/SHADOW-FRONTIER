using UnityEditor;

/// <summary>
/// Creates and registers SHADOW FRONTIER scenes as soon as the Unity
/// Editor finishes loading, before Unity Cloud Build checks Build Settings.
/// </summary>
[InitializeOnLoad]
public static class ShadowFrontierCloudBuildBootstrap
{
    static ShadowFrontierCloudBuildBootstrap()
    {
        EditorApplication.delayCall += GenerateScenesBeforeBuild;
    }

    private static void GenerateScenesBeforeBuild()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += GenerateScenesBeforeBuild;
            return;
        }

        ShadowFrontierSceneGenerator.GenerateAllScenes();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
