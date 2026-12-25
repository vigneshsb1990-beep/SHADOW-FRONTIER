using System.Collections;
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
    [SerializeField] private float attackHitDelay = 0.35f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string speedParameter = "Speed";
    [SerializeField] private string attackTrigger = "Attack";

    private CharacterController controller;
    private EnemyHealth enemyHealth;
    private float verticalVelocity;
    private float nextAttackTime;
    private bool attackPending;
    private Coroutine attackRoutine;

    public void Setup(PlayerHealth target)
    {
        player = target;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        enemyHealth = GetComponent<EnemyHealth>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (enemyHealth != null && enemyHealth.IsDead)
        {
            if (attackRoutine != null)
            {
                StopCoroutine(attackRoutine);
                attackRoutine = null;
                attackPending = false;
            }
            return;
        }

        if (player == null || player.IsDead)
        {
            SetMovementAnimation(0f);
            return;
        }

        Vector3 offset = player.transform.position - transform.position;
        offset.y = 0f;
        float distance = offset.magnitude;

        if (distance > detectionRange)
        {
            SetMovementAnimation(0f);
            ApplyGravity(Vector3.zero);
            return;
        }

        Vector3 direction = offset.normalized;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (distance > attackRange)
        {
            SetMovementAnimation(moveSpeed);
            ApplyGravity(direction * moveSpeed);
        }
        else
        {
            SetMovementAnimation(0f);
            ApplyGravity(Vector3.zero);
            TryAttack();
        }
    }

    private void SetMovementAnimation(float speed)
    {
        if (animator != null && !string.IsNullOrEmpty(speedParameter))
            animator.SetFloat(speedParameter, speed);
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

    private void TryAttack()
    {
        if (attackPending || Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + Mathf.Max(0.05f, attackCooldown);
        attackPending = true;

        if (animator != null && !string.IsNullOrEmpty(attackTrigger))
            animator.SetTrigger(attackTrigger);

        attackRoutine = StartCoroutine(ApplyAttackAtImpact());
    }

    private IEnumerator ApplyAttackAtImpact()
    {
        yield return new WaitForSeconds(Mathf.Max(0f, attackHitDelay));

        if ((enemyHealth == null || !enemyHealth.IsDead) &&
            player != null && !player.IsDead)
        {
            Vector3 toPlayer = player.transform.position - transform.position;
            toPlayer.y = 0f;

            if (toPlayer.magnitude <= Mathf.Max(0f, attackRange) + 0.25f)
            {
                float facing = Vector3.Dot(
                    transform.forward,
                    toPlayer.sqrMagnitude > 0.001f ? toPlayer.normalized : transform.forward
                );

                if (facing >= 0.25f)
                    player.TakeDamage(Mathf.Max(0f, attackDamage));
            }
        }

        attackPending = false;
        attackRoutine = null;
    }

    private void OnDisable()
    {
        if (attackRoutine != null)
            StopCoroutine(attackRoutine);

        attackRoutine = null;
        attackPending = false;
    }
}
