using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;
    [SerializeField] private PlayerMotor player;
    [SerializeField] private float movementRadius = 70f;

    public void Setup(
        RectTransform backgroundRect,
        RectTransform handleRect,
        PlayerMotor targetPlayer,
        float radius)
    {
        background = backgroundRect;
        handle = handleRect;
        player = targetPlayer;
        movementRadius = radius;
    }

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        if (background == null || handle == null || player == null) return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera,
            out Vector2 localPoint))
            return;

        Vector2 input = Vector2.ClampMagnitude(
            localPoint / Mathf.Max(1f, movementRadius), 1f
        );

        handle.anchoredPosition = input * movementRadius;
        player.SetMoveInput(input);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (handle != null) handle.anchoredPosition = Vector2.zero;
        if (player != null) player.SetMoveInput(Vector2.zero);
    }

    private void OnDisable()
    {
        if (handle != null) handle.anchoredPosition = Vector2.zero;
        if (player != null) player.SetMoveInput(Vector2.zero);
    }
}
