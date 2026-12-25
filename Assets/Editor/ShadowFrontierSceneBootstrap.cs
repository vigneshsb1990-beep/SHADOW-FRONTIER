using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class ShadowFrontierSceneBootstrap : IPreprocessBuildWithReport
{
    private const string Root = "Assets/ShadowFrontier/Scenes";
    private const string TrainingEnemyPrefabPath = "Assets/ShadowFrontier/Prefabs/TrainingEnemy.prefab";
    private static readonly string[] SceneNames =
    {
        "MainMenu", "WorldSelect", "FantasyWorld",
        "MilitaryWorld", "SurvivalWorld", "CityWorld"
    };

    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        // Always validate immediately before a player build. A scene filename
        // alone is not proof that it contains renderable game objects.
        EnsureScenesAreGenerated();
        ValidateScenesOrFailBuild();
    }

    private static bool ScenesNeedGeneration()
    {
        if (!File.Exists(TrainingEnemyPrefabPath))
            return true;

        foreach (string sceneName in SceneNames)
        {
            string path = Root + "/" + sceneName + ".unity";
            if (!File.Exists(path))
                return true;

            string yaml = File.ReadAllText(path);
            if (!yaml.Contains("m_Name: Main Camera") ||
                !yaml.Contains("m_Name: Canvas") ||
                !yaml.Contains("m_Name: EventSystem"))
                return true;

            if (sceneName == "MainMenu" &&
                !yaml.Contains("m_Name: Main Menu Controller"))
                return true;

            if (sceneName == "WorldSelect" &&
                !yaml.Contains("m_Name: World Selection Controller"))
                return true;

            if (sceneName.EndsWith("World") &&
                (!yaml.Contains("m_Name: Directional Light") ||
                 !yaml.Contains("m_Name: Player") ||
                 !yaml.Contains("m_Name: Enemy Spawner")))
                return true;
        }

        return false;
    }

    private static void EnsureScenesAreGenerated()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            throw new BuildFailedException(
                "SHADOW FRONTIER build stopped: Unity is still compiling or importing assets. " +
                "Wait for the Editor to become idle, then build again.");

        if (ScenesNeedGeneration())
            throw new BuildFailedException(
                "SHADOW FRONTIER build stopped safely: one or more scenes are missing or still " +
                "templates. No scenes were regenerated or overwritten. Open the project in Unity, " +
                "review/back up the existing scenes, then explicitly run " +
                "'Shadow Frontier > Generate All Game Scenes' only if you intend to create the starter scenes. " +
                "Re-check all six scenes before building.");

        Debug.Log(
            "SHADOW FRONTIER: all six scene files passed content validation; no scene regeneration performed.");
    }

    private static void ValidateScenesOrFailBuild()
    {
        if (ScenesNeedGeneration())
            throw new BuildFailedException(
                "SHADOW FRONTIER build stopped: scene files are missing or " +
                "empty. Check ShadowFrontierSceneGenerator errors.");

        foreach (string sceneName in SceneNames)
        {
            string scenePath = Root + "/" + sceneName + ".unity";
            bool registered = false;

            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled && scene.path == scenePath)
                {
                    registered = true;
                    break;
                }
            }

            if (!registered)
                throw new BuildFailedException(
                    "SHADOW FRONTIER build stopped: " + sceneName +
                    " is not enabled in Build Settings.");
        }

        Debug.Log(
            "SHADOW FRONTIER: pre-build scene validation passed for all six scenes.");
    }
}
