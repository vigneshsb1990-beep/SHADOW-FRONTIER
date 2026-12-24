
using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string hitTrigger = "Hit";
    [SerializeField] private string deathTrigger = "Die";

    [Header("Death")]
    [SerializeField] private float destroyDelay = 3f;

    private Renderer[] hitRenderers;
    private Material[][] hitMaterials;
    private Color[][] originalColors;
    private Coroutine flashRoutine;

    private float currentHealth;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = maxHealth;

        hitRenderers = GetComponentsInChildren<Renderer>();
        hitMaterials = new Material[hitRenderers.Length][];
        originalColors = new Color[hitRenderers.Length][];

        for (int i = 0; i < hitRenderers.Length; i++)
        {
            hitMaterials[i] = hitRenderers[i].materials;
            originalColors[i] = new Color[hitMaterials[i].Length];

            for (int j = 0; j < hitMaterials[i].Length; j++)
                originalColors[i][j] = hitMaterials[i][j].color;
        }

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        float actualDamage = Mathf.Min(damage, currentHealth);
        currentHealth = Mathf.Max(0f, currentHealth - actualDamage);

        ShowDamagePopup(actualDamage);
        TriggerHitFlash();

        if (currentHealth <= 0f)
        {
            Die();
            return;
        }

        if (animator != null && !string.IsNullOrEmpty(hitTrigger))
            animator.SetTrigger(hitTrigger);
    }

    private void TriggerHitFlash()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashWhite());
    }

    private IEnumerator FlashWhite()
    {
        for (int i = 0; i < hitMaterials.Length; i++)
        {
            for (int j = 0; j < hitMaterials[i].Length; j++)
                hitMaterials[i][j].color = Color.white;
        }

        yield return new WaitForSeconds(0.08f);

        for (int i = 0; i < hitMaterials.Length; i++)
        {
            for (int j = 0; j < hitMaterials[i].Length; j++)
                hitMaterials[i][j].color = originalColors[i][j];
        }

        flashRoutine = null;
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

