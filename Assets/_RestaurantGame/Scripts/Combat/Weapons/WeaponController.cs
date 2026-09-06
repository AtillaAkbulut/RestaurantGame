using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponDefinition weaponDefinition;

    [Header("References")]
    [SerializeField] private PlayerAimController aimController;
    [SerializeField] private Transform muzzlePoint;

    [Header("Visual")]
    [SerializeField] private GameObject weaponVisualRoot;
    [SerializeField] private Animator weaponAnimator;

    [Header("Hit Detection")]
    [SerializeField] private LayerMask hitMask;

    private int currentAmmo;
    private float nextFireTime;
    private bool isEquipped;

    private static readonly int ShootHash =
        Animator.StringToHash("Shoot");

    public WeaponDefinition Definition => weaponDefinition;
    public int CurrentAmmo => currentAmmo;
    public bool IsEquipped => isEquipped;
    public bool HasAmmo => currentAmmo > 0;

    private void Awake()
    {
        if (weaponDefinition != null)
        {
            currentAmmo =
                weaponDefinition.StartingAmmo;
        }

        SetEquipped(false);
    }

    public void SetEquipped(bool equipped)
    {
        isEquipped = equipped;

        if (weaponVisualRoot != null)
            weaponVisualRoot.SetActive(equipped);
    }

    public bool CanFire()
    {
        if (!isEquipped)
            return false;

        if (weaponDefinition == null)
            return false;

        if (aimController == null)
            return false;

        if (muzzlePoint == null)
            return false;

        if (currentAmmo <= 0)
            return false;

        if (Time.time < nextFireTime)
            return false;

        return true;
    }

    public void TryFire()
    {
        if (!CanFire())
            return;

        currentAmmo--;

        nextFireTime =
            Time.time + weaponDefinition.FireInterval;

        FireHitscan();

        if (weaponAnimator != null)
        {
            weaponAnimator.SetTrigger(ShootHash);
        }
    }

    private void FireHitscan()
    {
        Vector3 direction =
            aimController.AimDirection;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        Vector3 origin =
            muzzlePoint.position;

        if (!Physics.Raycast(
                origin,
                direction,
                out RaycastHit hit,
                weaponDefinition.Range,
                hitMask,
                QueryTriggerInteraction.Ignore))
        {
            Debug.DrawRay(
                origin,
                direction * weaponDefinition.Range,
                Color.red,
                1f
            );

            return;
        }

        Debug.DrawLine(
            origin,
            hit.point,
            Color.green,
            1f
        );

        HealthComponent health =
            hit.collider.GetComponentInParent<HealthComponent>();

        if (health == null)
            return;

        health.TakeDamage(
            weaponDefinition.Damage
        );
    }
}