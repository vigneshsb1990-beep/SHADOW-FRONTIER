using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Creates reusable, real Unity ParticleSystem/LineRenderer VFX prefabs.
/// These are editable Unity assets, not screenshots or browser-only effects.
/// Run from Shadow Frontier > VFX.
/// </summary>
public static class ShadowFrontierVfxBuilder
{
    private const string Root = "Assets/ShadowFrontier/VFX/Generated";

    [MenuItem("Shadow Frontier/VFX/Build Combat VFX Prefabs")]
    public static void BuildCombatVfx()
    {
        EnsureFolder("Assets/ShadowFrontier/VFX");
        EnsureFolder(Root);
        BuildMuzzleFlash();
        BuildImpactSparks();
        BuildExplosion();
        BuildSmokePlume();
        BuildTracer();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("SHADOW FRONTIER VFX",
            "Created editable VFX prefabs in " + Root +
            "\nAssign MuzzleFlash, ImpactSparks and Tracer to ShadowFrontierWeapon. " +
            "Explosion and SmokePlume can be used by mission and environment effects.", "OK");
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static ParticleSystem CreateParticles(string name, Vector3 position,
        int count, float lifetime, float size, float speed, float duration,
        Color start, Color end, ParticleSystemShapeType shape, float radius,
        bool loop = false, float gravity = 0f)
    {
        GameObject go = new GameObject(name);
        go.transform.position = position;
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = duration;
        main.loop = loop;
        main.startLifetime = lifetime;
        main.startSpeed = speed;
        main.startSize = size;
        main.startColor = start;
        main.gravityModifier = gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = Mathf.Max(count * 2, 64);
        main.stopAction = ParticleSystemStopAction.Destroy;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

        var sh = ps.shape;
        sh.enabled = true;
        sh.shapeType = shape;
        sh.radius = radius;

        var color = ps.colorOverLifetime;
        color.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(start, 0f), new GradientColorKey(end, 1f) },
            new[] { new GradientAlphaKey(start.a, 0f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;

        var sizeOver = ps.sizeOverLifetime;
        sizeOver.enabled = true;
        AnimationCurve curve = new AnimationCurve(
            new Keyframe(0f, 1f), new Keyframe(0.25f, 0.7f), new Keyframe(1f, 0f));
        sizeOver.size = new ParticleSystem.MinMaxCurve(1f, curve);

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = MakeParticleMaterial(name + "_Material", start);
        return ps;
    }

    private static Material MakeParticleMaterial(string name, Color tint)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        Material mat = new Material(shader);
        mat.name = name;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", tint);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", tint);
        string path = Root + "/" + name + ".mat";
        AssetDatabase.CreateAsset(mat, AssetDatabase.GenerateUniqueAssetPath(path));
        return mat;
    }

    private static void SaveParticlePrefab(string name, ParticleSystem ps)
    {
        string path = Root + "/" + name + ".prefab";
        PrefabUtility.SaveAsPrefabAsset(ps.gameObject, path);
        Object.DestroyImmediate(ps.gameObject);
    }

    private static void BuildMuzzleFlash()
    {
        var ps = CreateParticles("MuzzleFlash", Vector3.zero, 8, 0.055f,
            0.12f, 7f, 0.08f, new Color(1f, 0.72f, 0.18f, 1f),
            new Color(1f, 0.12f, 0.02f, 0f), ParticleSystemShapeType.Cone, 0.025f);
        var main = ps.main;
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.16f);
        SaveParticlePrefab("MuzzleFlash", ps);
    }

    private static void BuildImpactSparks()
    {
        var ps = CreateParticles("ImpactSparks", Vector3.zero, 22, 0.28f,
            0.035f, 8f, 0.32f, new Color(1f, 0.8f, 0.35f, 1f),
            new Color(1f, 0.18f, 0.02f, 0f), ParticleSystemShapeType.Hemisphere, 0.08f,
            false, 1.8f);
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.radial = new ParticleSystem.MinMaxCurve(1.5f, 4f);
        SaveParticlePrefab("ImpactSparks", ps);
    }

    private static void BuildExplosion()
    {
        var ps = CreateParticles("Explosion", Vector3.zero, 65, 0.9f,
            0.45f, 6f, 1f, new Color(1f, 0.55f, 0.12f, 1f),
            new Color(0.18f, 0.16f, 0.15f, 0f), ParticleSystemShapeType.Sphere, 0.35f,
            false, -0.15f);
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.radial = new ParticleSystem.MinMaxCurve(2f, 8f);
        SaveParticlePrefab("Explosion", ps);
    }

    private static void BuildSmokePlume()
    {
        var ps = CreateParticles("SmokePlume", Vector3.zero, 38, 3.5f,
            0.8f, 1.2f, 3.6f, new Color(0.24f, 0.25f, 0.27f, 0.62f),
            new Color(0.12f, 0.13f, 0.15f, 0f), ParticleSystemShapeType.Cone, 0.35f,
            false, -0.02f);
        var main = ps.main;
        main.startSize = new ParticleSystem.MinMaxCurve(0.35f, 1.25f);
        SaveParticlePrefab("SmokePlume", ps);
    }

    private static void BuildTracer()
    {
        GameObject go = new GameObject("RifleTracer");
        LineRenderer line = go.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = false;
        line.SetPosition(0, Vector3.zero);
        line.SetPosition(1, Vector3.forward);
        line.startWidth = 0.018f;
        line.endWidth = 0.004f;
        line.material = MakeParticleMaterial("RifleTracer_Material",
            new Color(1f, 0.82f, 0.35f, 1f));
        line.numCapVertices = 2;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        PrefabUtility.SaveAsPrefabAsset(go, Root + "/RifleTracer.prefab");
        Object.DestroyImmediate(go);
    }
}