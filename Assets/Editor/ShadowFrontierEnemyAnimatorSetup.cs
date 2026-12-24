
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;

public class ShadowFrontierEnemyAnimatorSetup
{
    private const string ControllerPath =
        "Assets/ShadowFrontier/Animations/Controllers/ShadowWarrior.controller";

    [MenuItem("Shadow Frontier/Setup Enemy Animator")]
    public static void CreateController()
    {
        string folder =
            "Assets/ShadowFrontier/Animations/Controllers";

        if (!AssetDatabase.IsValidFolder(folder))
        {
            Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();
        }

        AnimatorController controller =
            AnimatorController.CreateAnimatorControllerAtPath(
                ControllerPath
            );

        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine machine =
            controller.layers[0].stateMachine;

        AnimatorState idle = machine.AddState("Idle");
        AnimatorState run = machine.AddState("Run");
        AnimatorState attack = machine.AddState("Attack");
        AnimatorState hit = machine.AddState("Hit");
        AnimatorState death = machine.AddState("Death");

        machine.defaultState = idle;

        AnimatorStateTransition idleToRun =
            idle.AddTransition(run);
        idleToRun.hasExitTime = false;
        idleToRun.AddCondition(
            AnimatorConditionMode.Greater,
            0.1f,
            "Speed"
        );

        AnimatorStateTransition runToIdle =
            run.AddTransition(idle);
        runToIdle.hasExitTime = false;
        runToIdle.AddCondition(
            AnimatorConditionMode.Less,
            0.1f,
            "Speed"
        );

        AnimatorStateTransition anyToAttack =
            machine.AddAnyStateTransition(attack);
        anyToAttack.hasExitTime = false;
        anyToAttack.AddCondition(
            AnimatorConditionMode.If,
            0f,
            "Attack"
        );

        AnimatorStateTransition anyToHit =
            machine.AddAnyStateTransition(hit);
        anyToHit.hasExitTime = false;
        anyToHit.AddCondition(
            AnimatorConditionMode.If,
            0f,
            "Hit"
        );

        AnimatorStateTransition anyToDeath =
            machine.AddAnyStateTransition(death);
        anyToDeath.hasExitTime = false;
        anyToDeath.AddCondition(
            AnimatorConditionMode.If,
            0f,
            "Die"
        );

        AnimatorStateTransition attackToIdle =
            attack.AddTransition(idle);
        attackToIdle.hasExitTime = true;
        attackToIdle.exitTime = 1f;

        AnimatorStateTransition hitToIdle =
            hit.AddTransition(idle);
        hitToIdle.hasExitTime = true;
        hitToIdle.exitTime = 1f;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log(
            "Shadow Warrior Animator Controller created: " +
            ControllerPath
        );
    }
}
