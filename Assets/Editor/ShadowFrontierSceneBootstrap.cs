using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public class ShadowFrontierSceneBootstrap : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        EnsureScenesAreGenerated();
    }

    private const string MainMenuPath = "Assets/ShadowFrontier/Scenes/MainMenu.unity";

    static ShadowFrontierSceneBootstrap()
    {
        // Unity Cloud Build opens the project in batch mode. Generate the
        // actual scene objects before the Android player build begins.
        EditorApplication.delayCall += EnsureScenesAreGenerated;
    }

    private static void EnsureScenesAreGenerated()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += EnsureScenesAreGenerated;
            return;
        }

        bool needsGeneration = !File.Exists(MainMenuPath);

        if (!needsGeneration)
        {
            string sceneText = File.ReadAllText(MainMenuPath);
            needsGeneration = !sceneText.Contains("Main Menu Controller") ||
                              !sceneText.Contains("Canvas");
        }

        if (!needsGeneration)
            return;

        Debug.LogWarning(
            "SHADOW FRONTIER: scene files are empty or incomplete. " +
            "Generating the six playable starter scenes before build.");

        ShadowFrontierSceneGenerator.GenerateAllScenes();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log(
            "SHADOW FRONTIER: automatic scene generation completed. " +
            "Verify scene contents in the build log.");
    }
}
