using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private PlayerHealth player;

    [Header("Movement")]
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float rotationSpeed = 8f;
    [SerializeField] private float gravity = -20f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.8f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1.2f;

    private CharacterController controller;
    private float verticalVelocity;
    private float nextAttackTime;

    public void Setup(PlayerHealth target)
    {
        player = target;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (player == null || player.IsDead)
            return;

        Vector3 offset = player.transform.position - transform.position;
        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance > detectionRange)
        {
            ApplyGravity(Vector3.zero);
            return;
        }

        if (distance > attackRange)
        {
            Vector3 direction = offset.normalized;

            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            ApplyGravity(direction * moveSpeed);
        }
        else
        {
            ApplyGravity(Vector3.zero);
            AttackPlayer();
        }
    }

    private void ApplyGravity(Vector3 horizontalVelocity)
    {
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = horizontalVelocity;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    private void AttackPlayer()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;
        player.TakeDamage(attackDamage);
    }
}
