using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HealthComponent health;

    [Header("Regeneration")]
    [SerializeField] private float regenerationDelay = 4f;
    [SerializeField] private float regenerationPerSecond = 5f;

    private float timeSinceLastDamage;

    private void OnEnable()
    {
        if (health != null)
        {
            health.Damaged += OnDamaged;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Damaged -= OnDamaged;
        }
    }

    private void Update()
    {
        if (health == null || health.IsDead)
            return;

        if (health.CurrentHealth >= health.MaxHealth)
            return;

        timeSinceLastDamage += Time.deltaTime;

        if (timeSinceLastDamage < regenerationDelay)
            return;

        health.Heal(
            regenerationPerSecond * Time.deltaTime
        );
    }

    private void OnDamaged(float damage)
    {
        timeSinceLastDamage = 0f;
    }
}