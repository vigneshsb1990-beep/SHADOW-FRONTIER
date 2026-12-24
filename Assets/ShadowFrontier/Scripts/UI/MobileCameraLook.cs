using UnityEngine;
using UnityEngine.EventSystems;

public class MobileCameraLook : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private ThirdPersonCamera targetCamera;

    public void Setup(ThirdPersonCamera cameraController)
    {
        targetCamera = cameraController;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Start camera dragging.
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (targetCamera == null) return;

        targetCamera.SetLookInput(eventData.delta);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Stop camera dragging.
    }
}
