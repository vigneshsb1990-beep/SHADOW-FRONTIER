using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackDamage = 25f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackRadius = 1f;
    [SerializeField] private float attackCooldown = 0.7f;
    [SerializeField] private Transform attackPoint;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string attackTrigger = "Attack";

    [Header("Target Detection")]
    [SerializeField] private LayerMask enemyLayers = ~0;

    private float nextAttackTime;
    private PlayerHealth playerHealth;
    private readonly HashSet<EnemyHealth> damagedEnemies =
        new HashSet<EnemyHealth>();

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    public void Attack()
    {
        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + Mathf.Max(0.05f, attackCooldown);

        if (animator != null && !string.IsNullOrEmpty(attackTrigger))
            animator.SetTrigger(attackTrigger);

        float safeRange = Mathf.Max(0f, attackRange);
        float safeRadius = Mathf.Max(0.01f, attackRadius);

        Vector3 origin = attackPoint != null
            ? attackPoint.position
            : transform.position + Vector3.up;

        Vector3 center = origin + transform.forward * (safeRange * 0.5f);

        Collider[] targets = Physics.OverlapSphere(
            center,
            safeRadius,
            enemyLayers,
            QueryTriggerInteraction.Ignore
        );

        damagedEnemies.Clear();

        foreach (Collider target in targets)
        {
            if (target == null)
                continue;

            EnemyHealth enemy = target.GetComponentInParent<EnemyHealth>();

            if (enemy == null || enemy.IsDead)
                continue;

            if (enemy.transform == transform || enemy.transform.IsChildOf(transform))
                continue;

            if (damagedEnemies.Add(enemy))
                enemy.TakeDamage(Mathf.Max(0f, attackDamage));
        }
    }

    private void OnDrawGizmosSelected()
    {
        float safeRange = Mathf.Max(0f, attackRange);
        float safeRadius = Mathf.Max(0.01f, attackRadius);

        Vector3 origin = attackPoint != null
            ? attackPoint.position
            : transform.position + Vector3.up;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            origin + transform.forward * (safeRange * 0.5f),
            safeRadius
        );
    }
}
