using UnityEngine;
using UnityEngine.EventSystems;

public class MobileActionButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum ActionType
    {
        Jump,
        Sprint
    }

    [SerializeField] private PlayerMotor player;
    [SerializeField] private ActionType actionType;

    public void Setup(PlayerMotor target, ActionType type)
    {
        player = target;
        actionType = type;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null) return;

        if (actionType == ActionType.Jump)
            player.Jump();
        else
            player.SetSprint(true);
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
