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

    public void Attack()
    {
        PlayerHealth playerHealth = GetComponent<PlayerHealth>();

        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        if (animator != null && !string.IsNullOrEmpty(attackTrigger))
            animator.SetTrigger(attackTrigger);

        Vector3 origin = attackPoint != null
            ? attackPoint.position
            : transform.position + Vector3.up;

        Vector3 direction = transform.forward;

        Collider[] targets = Physics.OverlapSphere(
            origin + direction * attackRange * 0.5f,
            attackRadius,
            enemyLayers
        );

        foreach (Collider target in targets)
        {
            EnemyHealth enemy = target.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
                enemy.TakeDamage(attackDamage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = attackPoint != null
            ? attackPoint.position
            : transform.position + Vector3.up;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            origin + transform.forward * attackRange * 0.5f,
            attackRadius
        );
    }
}
