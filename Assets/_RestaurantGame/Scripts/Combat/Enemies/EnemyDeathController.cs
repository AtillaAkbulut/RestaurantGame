using UnityEngine;

public class EnemyDeathController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HealthComponent health;
    [SerializeField] private Animator animator;
    [SerializeField] private Collider bodyCollider;

    [Header("Animation")]
    [SerializeField] private string deathTrigger = "Death";

    [Header("Weapon")]
    [SerializeField] private GameObject weaponObject;


    private bool isDead;

    public bool IsDead => isDead;

    private void Awake()
    {
        if (health == null)
            health = GetComponent<HealthComponent>();

        if (bodyCollider == null)
            bodyCollider = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        if (health != null)
            health.Died += HandleDeath;
    }

    private void OnDisable()
    {
        if (health != null)
            health.Died -= HandleDeath;
    }

    private void HandleDeath()
    {
        if (isDead)
            return;

        isDead = true;

        if (bodyCollider != null)
            bodyCollider.enabled = false;

        if (weaponObject != null)
        {
            Destroy(weaponObject);
        }

        

        if (animator != null)
            animator.SetTrigger(deathTrigger);

        
    }
}