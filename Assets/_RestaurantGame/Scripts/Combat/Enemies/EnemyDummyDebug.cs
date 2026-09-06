using UnityEngine;

public class EnemyDummyDebug : MonoBehaviour
{
    [SerializeField] private HealthComponent health;

    private void OnEnable()
    {
        if (health != null)
        {
            health.Damaged += OnDamaged;
            health.Died += OnDied;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;
        }
    }

    private void OnDamaged(float damage)
    {
        Debug.Log(
            $"{name} took {damage} damage. HP: {health.CurrentHealth}/{health.MaxHealth}"
        );
    }

    private void OnDied()
    {
        Debug.Log($"{name} died.");
    }
}