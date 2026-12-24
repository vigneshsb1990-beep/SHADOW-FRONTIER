using UnityEngine;
using UnityEngine.UI;

public class CombatHUD : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image healthFill;
    [SerializeField] private GameObject defeatPanel;

    public void Setup(PlayerHealth health, Image fill, GameObject defeat)
    {
        playerHealth = health;
        healthFill = fill;
        defeatPanel = defeat;
    }

    private void Start()
    {
        if (defeatPanel != null)
            defeatPanel.SetActive(false);

        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (playerHealth == null)
            return;

        if (healthFill != null)
        {
            healthFill.fillAmount =
                (float)playerHealth.CurrentHealth /
                playerHealth.MaxHealth;
        }

        if (defeatPanel != null)
            defeatPanel.SetActive(playerHealth.IsDead);
    }
}
