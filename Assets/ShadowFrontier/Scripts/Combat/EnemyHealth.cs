using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Death")]
    [SerializeField] private Animator animator;
    [SerializeField] private string deathTrigger = "Die";
    [SerializeField] private float destroyDelay = 3f;

    private float currentHealth;
    private bool isDead;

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

        float actualDamage = Mathf.Min(damage, currentHealth);
        currentHealth = Mathf.Max(0f, currentHealth - damage);

        ShowDamagePopup(actualDamage);

        if (currentHealth <= 0f)
            Die();
    }


    private void ShowDamagePopup(float damage)
    {
        GameObject popupObject = new GameObject(
            "Damage Popup",
            typeof(RectTransform),
            typeof(Canvas));

        popupObject.transform.position =
            transform.position + Vector3.up * 1.8f;

        popupObject.transform.localScale = Vector3.one * 0.01f;

        Canvas canvas = popupObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 10;

        RectTransform rect = popupObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(180, 60);

        DamagePopup popup = popupObject.AddComponent<DamagePopup>();
        popup.Setup(damage);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (animator != null && !string.IsNullOrEmpty(deathTrigger))
            animator.SetTrigger(deathTrigger);

        Collider[] colliders = GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
            col.enabled = false;

        Destroy(gameObject, destroyDelay);
    }
}
