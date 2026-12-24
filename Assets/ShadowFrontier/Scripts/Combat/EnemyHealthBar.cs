using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private Image healthFill;

    public void Setup(EnemyHealth target, Image fill)
    {
        enemyHealth = target;
        healthFill = fill;
    }

    private void LateUpdate()
    {
        if (enemyHealth == null || enemyHealth.IsDead)
        {
            gameObject.SetActive(false);
            return;
        }

        if (healthFill != null && enemyHealth.MaxHealth > 0f)
        {
            healthFill.fillAmount =
                enemyHealth.CurrentHealth / enemyHealth.MaxHealth;
        }

        Camera cam = Camera.main;

        if (cam != null)
        {
            transform.rotation = Quaternion.LookRotation(
                transform.position - cam.transform.position);
        }
    }
}
