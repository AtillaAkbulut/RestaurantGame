using UnityEngine;

public class PlayerDamageTester : MonoBehaviour
{
    [SerializeField] private HealthComponent playerHealth;
    [SerializeField] private float testDamage = 25f;

    [ContextMenu("Damage Player")]
    private void DamagePlayer()
    {
        if (playerHealth == null)
            return;

        playerHealth.TakeDamage(testDamage);

        Debug.Log(
            $"Player damaged: {playerHealth.CurrentHealth}/{playerHealth.MaxHealth}"
        );
    }
}