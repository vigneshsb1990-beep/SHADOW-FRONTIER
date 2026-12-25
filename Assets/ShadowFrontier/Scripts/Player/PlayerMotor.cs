using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private float gravity = -20f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.8f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string speedParameter = "Speed";

    private CharacterController controller;
    private Vector2 joystickInput;
    private float verticalVelocity;
    private bool sprinting;
    private bool jumpRequested;
    private bool movementEnabled = true;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;

        if (!enabled)
        {
            joystickInput = Vector2.zero;
            sprinting = false;
            jumpRequested = false;
            verticalVelocity = 0f;
            SetMovementAnimation(0f);
        }
    }

    public void SetMoveInput(Vector2 input)
    {
        joystickInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void SetSprint(bool value)
    {
        sprinting = value;
    }

    public void Jump()
    {
        jumpRequested = true;
    }

    private void Update()
    {
        if (!movementEnabled)
            return;

        Vector2 input = joystickInput;

#if ENABLE_LEGACY_INPUT_MANAGER
        Vector2 keyboard = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        input = Vector2.ClampMagnitude(input + keyboard, 1f);
#endif

        Transform cam = cameraTransform != null
            ? cameraTransform
            : (Camera.main != null ? Camera.main.transform : transform);

        Vector3 forward = cam.forward;
        Vector3 right = cam.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction =
            forward * input.y + right * input.x;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (jumpRequested && controller.isGrounded)
        {
            verticalVelocity =
                Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        jumpRequested = false;

        verticalVelocity += gravity * Time.deltaTime;

        float speed = sprinting ? sprintSpeed : moveSpeed;

        Vector3 velocity = direction * speed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
        SetMovementAnimation(direction.magnitude * speed);
    }

    private void SetMovementAnimation(float speed)
    {
        if (animator != null && !string.IsNullOrEmpty(speedParameter))
            animator.SetFloat(speedParameter, speed);
    }

    private void OnDisable()
    {
        joystickInput = Vector2.zero;
        sprinting = false;
        jumpRequested = false;
        SetMovementAnimation(0f);
    }
}
