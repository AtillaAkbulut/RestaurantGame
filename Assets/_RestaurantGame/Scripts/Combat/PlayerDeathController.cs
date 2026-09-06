using UnityEngine;

public class PlayerDeathController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HealthComponent health;
    [SerializeField] private Animator animator;

    [Header("Systems To Disable")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInteractor playerInteractor;
    [SerializeField] private PlayerAimController aimController;
    [SerializeField] private PlayerFacingController facingController;
    [SerializeField] private PlayerEquipmentController equipmentController;
    [SerializeField] private WeaponController weaponController;

    private static readonly int DeathHash =
        Animator.StringToHash("Death");

    private bool isDead;

    public bool IsDead => isDead;

    private void Awake()
    {
        if (health == null)
            health = GetComponent<HealthComponent>();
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

        // Elimizde carry item varsa yere býrak.
        PlayerCarryController carryController =
            GetComponent<PlayerCarryController>();

        if (carryController != null &&
            carryController.IsCarrying)
        {
            carryController.DropCurrentItem();
        }

        // Silah görselini kapat.
        if (weaponController != null)
            weaponController.SetEquipped(false);

        // Gameplay sistemlerini kapat.
        if (playerController != null)
            playerController.enabled = false;

        if (playerInteractor != null)
            playerInteractor.enabled = false;

        if (aimController != null)
            aimController.enabled = false;

        if (facingController != null)
            facingController.enabled = false;

        if (equipmentController != null)
            equipmentController.enabled = false;

        if (weaponController != null)
            weaponController.enabled = false;

        // En son death animation.
        if (animator != null)
            animator.SetTrigger(DeathHash);

        Debug.Log("Player died.");
    }
}