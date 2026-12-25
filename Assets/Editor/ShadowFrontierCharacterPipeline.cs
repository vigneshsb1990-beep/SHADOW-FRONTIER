using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Converts a selected authored FBX character into a Humanoid prefab.
/// The FBX must contain a valid humanoid skeleton and real animation clips.
/// This tool never generates placeholder geometry or fake animation.
/// </summary>
public static class ShadowFrontierCharacterPipeline
{
    private const string OutputRoot = "Assets/ShadowFrontier/Characters/Generated";

    [MenuItem("Shadow Frontier/Characters/Build Humanoid Prefab From Selected FBX")]
    private static void BuildFromSelectedFbx()
    {
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(path) || !path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
        {
            EditorUtility.DisplayDialog("Character pipeline",
                "Select an authored FBX character asset in the Project window first.", "OK");
            return;
        }

        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null)
        {
            EditorUtility.DisplayDialog("Character pipeline", "Unity could not read this FBX importer.", "OK");
            return;
        }

        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation = true;
        importer.optimizeGameObjects = false;
        importer.SaveAndReimport();

        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (model == null)
        {
            EditorUtility.DisplayDialog("Character pipeline", "FBX model could not be loaded after reimport.", "OK");
            return;
        }

        Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(path)
            .OfType<Avatar>().FirstOrDefault(a => a != null && a.isValid && a.isHuman);
        AnimationClip[] clips = AssetDatabase.LoadAllAssetsAtPath(path)
            .OfType<AnimationClip>()
            .Where(c => c != null && !c.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (avatar == null)
        {
            EditorUtility.DisplayDialog("Character pipeline",
                "No valid Humanoid Avatar was produced. Check the FBX bone mapping in the Model Importer.", "OK");
            return;
        }

        if (clips.Length == 0)
        {
            EditorUtility.DisplayDialog("Character pipeline",
                "The FBX has no imported animation clips. Import real animation clips before building the prefab.", "OK");
            return;
        }

        Directory.CreateDirectory(OutputRoot);
        string safeName = Path.GetFileNameWithoutExtension(path).Replace(" ", "_");
        string controllerPath = OutputRoot + "/" + safeName + "_Animator.controller";
        string prefabPath = OutputRoot + "/" + safeName + "_Character.prefab";

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Aiming", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Fire", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Reload", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        AnimationClip idleClip = FindClip(clips, "idle", "stand");
        AnimationClip locomotionClip = FindClip(clips, "run", "walk", "locomotion");
        AnimationClip fireClip = FindClip(clips, "fire", "shoot", "rifle");
        AnimationClip reloadClip = FindClip(clips, "reload");
        AnimationClip hitClip = FindClip(clips, "hit", "damage");
        AnimationClip deathClip = FindClip(clips, "death", "die");

        if (idleClip == null) idleClip = clips[0];
        AnimatorState idle = sm.AddState("Idle");
        idle.motion = idleClip;
        sm.defaultState = idle;

        if (locomotionClip != null)
        {
            AnimatorState move = sm.AddState("Locomotion");
            move.motion = locomotionClip;
            AnimatorStateTransition toMove = idle.AddTransition(move);
            toMove.hasExitTime = false;
            toMove.AddCondition(AnimatorConditionMode.Greater, 0.12f, "Speed");
            AnimatorStateTransition toIdle = move.AddTransition(idle);
            toIdle.hasExitTime = false;
            toIdle.AddCondition(AnimatorConditionMode.Less, 0.12f, "Speed");
        }

        AddActionState(sm, idle, "Fire", fireClip, "Fire");
        AddActionState(sm, idle, "Reload", reloadClip, "Reload");
        AddActionState(sm, idle, "Hit", hitClip, "Hit");
        AddActionState(sm, idle, "Death", deathClip, "Die");

        GameObject instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
        if (instance == null) instance = UnityEngine.Object.Instantiate(model);
        instance.name = safeName + "_Character";

        Animator animator = instance.GetComponent<Animator>();
        if (animator == null) animator = instance.AddComponent<Animator>();
        animator.avatar = avatar;
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;

        if (instance.GetComponent<CharacterController>() == null)
            instance.AddComponent<CharacterController>();
        if (instance.GetComponent<PlayerMotor>() == null)
            instance.AddComponent<PlayerMotor>();
        if (instance.GetComponent<PlayerHealth>() == null)
            instance.AddComponent<PlayerHealth>();
        ShadowFrontierHumanoidDriver driver = instance.GetComponent<ShadowFrontierHumanoidDriver>();
        if (driver == null) driver = instance.AddComponent<ShadowFrontierHumanoidDriver>();

        PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
        UnityEngine.Object.DestroyImmediate(instance);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));

        EditorUtility.DisplayDialog("Character pipeline complete",
            "Created a Humanoid prefab using the selected authored FBX and its imported animation clips:\n" +
            prefabPath + "\n\nReview the Avatar mapping and animation state assignments before use.", "OK");
    }

    private static AnimationClip FindClip(AnimationClip[] clips, params string[] terms)
    {
        return clips.FirstOrDefault(c => terms.Any(t =>
            c.name.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0));
    }

    private static void AddActionState(AnimatorStateMachine sm, AnimatorState idle,
        string stateName, AnimationClip clip, string trigger)
    {
        if (clip == null) return;
        AnimatorState state = sm.AddState(stateName);
        state.motion = clip;
        AnimatorStateTransition transition = sm.AddAnyStateTransition(state);
        transition.hasExitTime = false;
        transition.duration = 0.08f;
        transition.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        if (stateName == "Death") return;
        AnimatorStateTransition back = state.AddTransition(idle);
        back.hasExitTime = true;
        back.exitTime = 0.92f;
        back.duration = 0.08f;
    }
}