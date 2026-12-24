using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private float lookHeight = 1.5f;

    [Header("Camera Position")]
    [SerializeField] private float distance = 5f;
    [SerializeField] private float height = 3f;
    [SerializeField] private float followSpeed = 10f;

    [Header("Camera Rotation")]
    [SerializeField] private float touchSensitivity = 0.15f;
    [SerializeField] private float minimumPitch = -25f;
    [SerializeField] private float maximumPitch = 65f;

    [Header("Collision")]
    [SerializeField] private float collisionRadius = 0.25f;
    [SerializeField] private LayerMask collisionLayers = ~0;

    private float yaw;
    private float pitch = 15f;
    private bool initialized;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        if (target != null && !initialized)
        {
            yaw = target.eulerAngles.y;
            initialized = true;
        }
    }

    // Called by the mobile camera touch controller.
    public void SetLookInput(Vector2 delta)
    {
        yaw += delta.x * touchSensitivity;
        pitch -= delta.y * touchSensitivity;

        pitch = Mathf.Clamp(
            pitch,
            minimumPitch,
            maximumPitch
        );
    }

    private void LateUpdate()
    {
        if (target == null) return;

        if (!initialized)
        {
            yaw = target.eulerAngles.y;
            initialized = true;
        }

        Vector3 focusPoint =
            target.position + Vector3.up * lookHeight;

        Quaternion rotation =
            Quaternion.Euler(pitch, yaw, 0f);

        Vector3 desiredPosition =
            focusPoint + rotation * new Vector3(0f, 0f, -distance);

        // Prevent camera clipping through obstacles.
        Vector3 direction = desiredPosition - focusPoint;
        float desiredDistance = direction.magnitude;

        if (Physics.SphereCast(
            focusPoint,
            collisionRadius,
            direction.normalized,
            out RaycastHit hit,
            desiredDistance,
            collisionLayers,
            QueryTriggerInteraction.Ignore))
        {
            desiredPosition =
                focusPoint + direction.normalized *
                Mathf.Max(0.3f, hit.distance - collisionRadius);
        }

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );

        transform.rotation = rotation;
    }
}
