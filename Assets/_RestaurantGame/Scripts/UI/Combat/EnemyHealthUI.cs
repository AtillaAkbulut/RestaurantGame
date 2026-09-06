using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthUI : MonoBehaviour
{
    [SerializeField] private HealthComponent health;
    [SerializeField] private GameObject uiRoot;
    [SerializeField] private Slider healthSlider;

    [Header("Visibility")]
    [SerializeField] private bool hideAtFullHealth = true;

    private void OnEnable()
    {
        if (health != null)
        {
            health.HealthChanged += OnHealthChanged;
            health.Died += OnDied;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.HealthChanged -= OnHealthChanged;
            health.Died -= OnDied;
        }
    }

    private void Start()
    {
        Refresh();
    }

    private void OnHealthChanged(float current, float max)
    {
        Refresh();
    }

    private void OnDied()
    {
        if (uiRoot != null)
            uiRoot.SetActive(false);
    }

    private void Refresh()
    {
        if (health == null ||
            healthSlider == null)
            return;

        float normalized =
            health.MaxHealth > 0f
            ? health.CurrentHealth / health.MaxHealth
            : 0f;

        healthSlider.value = normalized;

        if (uiRoot != null)
        {
            bool shouldShow =
                !health.IsDead &&
                (!hideAtFullHealth ||
                 health.CurrentHealth < health.MaxHealth);

            uiRoot.SetActive(shouldShow);
        }
    }
}