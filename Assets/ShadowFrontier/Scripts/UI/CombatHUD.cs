using UnityEngine;
using UnityEngine.UI;

public class CombatHUD : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image healthFill;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private Image damageFlash;

    private float previousHealth;
    private float flashAlpha;

    public void Setup(
        PlayerHealth health,
        Image fill,
        GameObject defeat,
        Image flash)
    {
        playerHealth = health;
        healthFill = fill;
        defeatPanel = defeat;
        damageFlash = flash;

        if (playerHealth != null)
            previousHealth = playerHealth.CurrentHealth;

        SetFlash(0f);
    }

    private void Start()
    {
        if (defeatPanel != null)
            defeatPanel.SetActive(false);

        Refresh();
    }

    private void Update()
    {
        if (playerHealth == null)
            return;

        float currentHealth = playerHealth.CurrentHealth;

        if (currentHealth < previousHealth)
            flashAlpha = 0.45f;

        previousHealth = currentHealth;

        flashAlpha = Mathf.MoveTowards(
            flashAlpha, 0f, 2.5f * Time.deltaTime);

        SetFlash(flashAlpha);
        Refresh();
    }

    private void SetFlash(float alpha)
    {
        if (damageFlash != null)
            damageFlash.color = new Color(1f, 0f, 0f, alpha);
    }

    private void Refresh()
    {
        if (playerHealth == null)
            return;

        if (healthFill != null && playerHealth.MaxHealth > 0f)
            healthFill.fillAmount =
                playerHealth.CurrentHealth / playerHealth.MaxHealth;

        if (defeatPanel != null)
            defeatPanel.SetActive(playerHealth.IsDead);
    }
}
