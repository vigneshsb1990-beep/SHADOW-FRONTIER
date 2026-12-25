using UnityEngine;
using UnityEngine.EventSystems;

public class MobileActionButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum ActionType
    {
        Jump,
        Sprint,
        Attack,
        Fire,
        Reload
    }

    [SerializeField] private PlayerMotor player;
    [SerializeField] private PlayerCombat combat;
    [SerializeField] private ActionType actionType;
    [SerializeField] private ShadowFrontierWeapon weapon;

    public void Setup(
        PlayerMotor target,
        ActionType type,
        PlayerCombat combatTarget = null)
    {
        player = target;
        actionType = type;
        combat = combatTarget;
    }

    public void SetupWeapon(ShadowFrontierWeapon target, ActionType type)
    {
        weapon = target;
        actionType = type;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (actionType == ActionType.Jump)
        {
            if (player != null)
                player.Jump();
        }
        else if (actionType == ActionType.Sprint)
        {
            if (player != null)
                player.SetSprint(true);
        }
        else if (actionType == ActionType.Attack)
        {
            if (combat != null) combat.Attack();
        }
        else if (actionType == ActionType.Fire)
        {
            if (weapon != null) weapon.Fire();
        }
        else if (actionType == ActionType.Reload)
        {
            if (weapon != null) weapon.Reload();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        StopSprint();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StopSprint();
    }

    private void StopSprint()
    {
        if (player != null && actionType == ActionType.Sprint)
            player.SetSprint(false);
    }

    private void OnDisable()
    {
        StopSprint();
    }
}
