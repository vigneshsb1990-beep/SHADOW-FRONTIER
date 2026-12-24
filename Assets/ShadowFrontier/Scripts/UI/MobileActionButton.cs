using UnityEngine;
using UnityEngine.EventSystems;

public class MobileActionButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum ActionType
    {
        Jump,
        Sprint,
        Attack
    }

    [SerializeField] private PlayerMotor player;
    [SerializeField] private PlayerCombat combat;
    [SerializeField] private ActionType actionType;

    public void Setup(
        PlayerMotor target,
        ActionType type,
        PlayerCombat combatTarget = null)
    {
        player = target;
        actionType = type;
        combat = combatTarget;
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
            if (combat != null)
                combat.Attack();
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
