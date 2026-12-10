using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private GameObject content;
    [SerializeField] private Image fill;

    private Health bossHealth;

    private void OnEnable()
    {
        Boss.OnSpawned += Show;
        Boss.OnDefeated += Hide;
        content.SetActive(false);
    }

    private void OnDisable()
    {
        Boss.OnSpawned -= Show;
        Boss.OnDefeated -= Hide;
        Unsubscribe();
    }

    private void Show(Health health)
    {
        Unsubscribe();

        bossHealth = health;
        bossHealth.OnHealthChanged += Refresh;
        Refresh(health.CurrentHealth, health.MaxHealth);
        content.SetActive(true);
    }

    private void Hide()
    {
        Unsubscribe();
        content.SetActive(false);
    }

    private void Unsubscribe()
    {
        if (bossHealth == null) return;

        bossHealth.OnHealthChanged -= Refresh;
        bossHealth = null;
    }

    private void Refresh(int current, int max)
    {
        fill.fillAmount = (float)current / max;
    }
}