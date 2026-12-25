using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class ShadowFrontierURPSetup
{
    private const string SettingsRoot = "Assets/ShadowFrontier/Settings";
    private const string RendererPath = SettingsRoot + "/ShadowFrontier_UniversalRenderer.asset";
    private const string PipelinePath = SettingsRoot + "/ShadowFrontier_URPAsset.asset";

    [MenuItem("Shadow Frontier/Configure URP Pipeline")]
    public static void ConfigureURP()
    {
        UniversalRenderPipelineAsset asset = EnsureConfigured();
        if (asset != null)
            Debug.Log("SHADOW FRONTIER: URP pipeline ready (" + AssetDatabase.GetAssetPath(asset) + ").");
    }

    public static UniversalRenderPipelineAsset EnsureConfigured()
    {
        // Preserve any existing valid URP pipeline already assigned by the developer.
        if (GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset existingDefault)
        {
            AssignToQualityLevels(existingDefault);
            return existingDefault;
        }

        EnsureFolder("Assets/ShadowFrontier");
        EnsureFolder(SettingsRoot);

        UniversalRendererData rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
        if (rendererData == null)
        {
            rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(rendererData, RendererPath);
            EditorUtility.SetDirty(rendererData);
            AssetDatabase.SaveAssets();
        }

        UniversalRenderPipelineAsset pipelineAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
        if (pipelineAsset == null)
        {
            pipelineAsset = UniversalRenderPipelineAsset.Create(rendererData);
            AssetDatabase.CreateAsset(pipelineAsset, PipelinePath);
            EditorUtility.SetDirty(pipelineAsset);
            AssetDatabase.SaveAssets();
        }

        GraphicsSettings.defaultRenderPipeline = pipelineAsset;
        EditorUtility.SetDirty(GraphicsSettings.GetGraphicsSettings());

        AssignToQualityLevels(pipelineAsset);

        AssetDatabase.SaveAssets();
        Debug.Log(
            "SHADOW FRONTIER: Assigned URP pipeline '" + pipelineAsset.name +
            "' to GraphicsSettings and QualitySettings.");
        return pipelineAsset;
    }

    private static void AssignToQualityLevels(UniversalRenderPipelineAsset pipelineAsset)
    {
        string[] qualityNames = QualitySettings.names;
        if (qualityNames == null || qualityNames.Length == 0)
        {
            if (QualitySettings.renderPipeline != pipelineAsset)
                QualitySettings.renderPipeline = pipelineAsset;
            return;
        }

        int previousLevel = QualitySettings.GetQualityLevel();
        for (int i = 0; i < qualityNames.Length; i++)
        {
            QualitySettings.SetQualityLevel(i, false);
            if (!(QualitySettings.renderPipeline is UniversalRenderPipelineAsset))
                QualitySettings.renderPipeline = pipelineAsset;
        }

        QualitySettings.SetQualityLevel(previousLevel, false);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folderName = Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent))
            EnsureFolder(parent);

        AssetDatabase.CreateFolder(parent, folderName);
    }
}
