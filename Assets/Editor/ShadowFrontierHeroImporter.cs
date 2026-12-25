using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Unity.Netcode;
using System.Linq;

public static class ShadowFrontierHeroImporter
{
    private const string Source = "Assets/ShadowFrontier/Characters/Source";
    private const string Prefabs = "Assets/ShadowFrontier/Characters/Prefabs";
    private const string Controllers = "Assets/ShadowFrontier/Animations/HeroControllers";

    [MenuItem("Shadow Frontier/Import Cinematic Hero GLBs")]
    public static void ImportAll()
    {
        EnsureFolder("Assets/ShadowFrontier/Characters");
        EnsureFolder(Source);
        EnsureFolder(Prefabs);
        EnsureFolder("Assets/ShadowFrontier/Animations");
        EnsureFolder(Controllers);
        AssetDatabase.Refresh();

        string[] files = Directory.GetFiles(Source, "*.glb", SearchOption.TopDirectoryOnly);
        int imported = 0;
        foreach (string file in files)
        {
            string path = file.Replace("\\", "/");
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (model == null)
            {
                Debug.LogError("Hero GLB could not be imported: " + path);
                continue;
            }

            Object[] all = AssetDatabase.LoadAllAssetsAtPath(path);
            AnimationClip[] clips = all.OfType<AnimationClip>().ToArray();

            string heroName = Path.GetFileNameWithoutExtension(path);
            string controllerPath = Controllers + "/" + heroName + ".controller";
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            ConfigureHeroController(controller, clips);

            GameObject instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
            if (instance == null) continue;
            instance.name = heroName;
            Animator animator = instance.GetComponentInChildren<Animator>();
            if (animator == null) animator = instance.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;

            string prefabPath = Prefabs + "/" + heroName + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);

            if (heroName == "Shadow_Warrior")
            {
                if (instance.GetComponent<NetworkObject>() == null)
                    instance.AddComponent<NetworkObject>();
                if (instance.GetComponent<OnlinePlayerAvatar>() == null)
                    instance.AddComponent<OnlinePlayerAvatar>();
                EnsureFolder("Assets/Resources");
                PrefabUtility.SaveAsPrefabAsset(instance, "Assets/Resources/OnlinePlayer.prefab");
            }
            Object.DestroyImmediate(instance);
            imported++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Hero import finished. Prefabs created: " + imported +
                  ". Source GLBs found: " + files.Length +
                  ". Review every rig and animation in Unity before gameplay use.");
    }

    private static void ConfigureHeroController(AnimatorController controller, AnimationClip[] clips)
    {
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState idle = AddClipState(controller, clips, "Idle", "idle");
        AnimatorState run = AddClipState(controller, clips, "Run", "run");
        AnimatorState attack = AddClipState(controller, clips, "Attack", "attack");
        AnimatorState hit = AddClipState(controller, clips, "Hit", "hit");
        AnimatorState death = AddClipState(controller, clips, "Death", "death");

        if (idle != null && run != null)
        {
            AnimatorStateTransition idleToRun = idle.AddTransition(run);
            idleToRun.hasExitTime = false;
            idleToRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");

            AnimatorStateTransition runToIdle = run.AddTransition(idle);
            runToIdle.hasExitTime = false;
            runToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        }

        if (attack != null)
        {
            AnimatorStateTransition anyToAttack = machine.AddAnyStateTransition(attack);
            anyToAttack.hasExitTime = false;
            anyToAttack.AddCondition(AnimatorConditionMode.If, 0f, "Attack");

            if (idle != null)
            {
                AnimatorStateTransition attackToIdle = attack.AddTransition(idle);
                attackToIdle.hasExitTime = true;
                attackToIdle.exitTime = 1f;
            }
        }

        if (hit != null)
        {
            AnimatorStateTransition anyToHit = machine.AddAnyStateTransition(hit);
            anyToHit.hasExitTime = false;
            anyToHit.AddCondition(AnimatorConditionMode.If, 0f, "Hit");

            if (idle != null)
            {
                AnimatorStateTransition hitToIdle = hit.AddTransition(idle);
                hitToIdle.hasExitTime = true;
                hitToIdle.exitTime = 1f;
            }
        }

        if (death != null)
        {
            AnimatorStateTransition anyToDeath = machine.AddAnyStateTransition(death);
            anyToDeath.hasExitTime = false;
            anyToDeath.AddCondition(AnimatorConditionMode.If, 0f, "Die");
        }
    }

    private static AnimatorState AddClipState(AnimatorController controller, AnimationClip[] clips,
        string stateName, string match)
    {
        AnimationClip clip = null;
        if (clips != null)
            foreach (AnimationClip candidate in clips)
                if (candidate != null && candidate.name.ToLowerInvariant().Contains(match))
                { clip = candidate; break; }

        if (clip == null)
        {
            Debug.LogWarning("No " + stateName + " clip found for " + controller.name);
            return null;
        }

        AnimatorState state = controller.layers[0].stateMachine.AddState(stateName);
        state.motion = clip;
        if (stateName == "Idle") controller.layers[0].stateMachine.defaultState = state;
        return state;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
