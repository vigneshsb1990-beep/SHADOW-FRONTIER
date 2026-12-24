using UnityEngine;

public enum ShadowFrontierWorld
{
    Fantasy,
    Military,
    Survival,
    City
}

[CreateAssetMenu(
    fileName = "WorldDefinition",
    menuName = "Shadow Frontier/World Definition"
)]
public class WorldDefinition : ScriptableObject
{
    public ShadowFrontierWorld worldType;
    public string displayName;
    [TextArea] public string description;
    public SceneReference scene;
}

// A lightweight string-based scene reference keeps this starter package
// independent of Addressables and other external packages.
[System.Serializable]
public class SceneReference
{
    public string sceneName;
}
