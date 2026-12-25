using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Damage Protection")]
    [SerializeField] private float damageCooldown = 0.75f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string hitTrigger = "Hit";
    [SerializeField] private string deathTrigger = "Die";

    private float currentHealth;
    private bool isDead;
    private float nextDamageTime;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        if (Time.time < nextDamageTime)
            return;

        nextDamageTime = Time.time + damageCooldown;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        Debug.Log("Player health: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
            return;
        }

        if (animator != null && !string.IsNullOrEmpty(hitTrigger))
            animator.SetTrigger(hitTrigger);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (animator != null && !string.IsNullOrEmpty(deathTrigger))
            animator.SetTrigger(deathTrigger);

        PlayerMotor motor = GetComponent<PlayerMotor>();

        if (motor != null)
            motor.SetMovementEnabled(false);

        Debug.Log("PLAYER DEFEATED");
    }

    public void RestoreHealth(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }
}
