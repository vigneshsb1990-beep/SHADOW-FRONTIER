using UnityEngine;

/// <summary>
/// Drives an authored Humanoid Animator from the character controller and
/// combat state. Uses parameters that can be mapped in the production rig.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class ShadowFrontierHumanoidDriver : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerMotor motor;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private string speedParameter = "Speed";
    [SerializeField] private string groundedParameter = "Grounded";
    [SerializeField] private string aimParameter = "Aiming";
    [SerializeField] private string deathTrigger = "Die";
    [SerializeField] private float dampTime = 0.12f;

    private CharacterController controller;
    private bool deathSent;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (motor == null) motor = GetComponent<PlayerMotor>();
        if (health == null) health = GetComponent<PlayerHealth>();
        if (animator != null) animator.applyRootMotion = false;
    }

    private void Update()
    {
        if (animator == null) return;
        Vector3 horizontal = controller.velocity;
        horizontal.y = 0f;
        animator.SetFloat(speedParameter, horizontal.magnitude, dampTime, Time.deltaTime);
        animator.SetBool(groundedParameter, controller.isGrounded);

        if (health != null && health.IsDead && !deathSent)
        {
            deathSent = true;
            if (!string.IsNullOrEmpty(deathTrigger)) animator.SetTrigger(deathTrigger);
            if (motor != null) motor.SetMovementEnabled(false);
        }
    }

    public void SetAiming(bool value)
    {
        if (animator != null) animator.SetBool(aimParameter, value);
    }

    public void TriggerHit()
    {
        if (animator != null) animator.SetTrigger("Hit");
    }
}
