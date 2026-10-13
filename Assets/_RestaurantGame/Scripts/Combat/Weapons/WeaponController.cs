//WeaponController

using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponDefinition weaponDefinition;

    [Header("References")]
    [SerializeField] private PlayerAimController aimController;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Transform weaponRayOrigin;
    [SerializeField] private Projectile projectilePrefab;

    [Header("Visual")]
    [SerializeField] private GameObject weaponVisualRoot;
    [SerializeField] private Animator weaponAnimator;

    [Header("Hit Detection")]
    [SerializeField] private LayerMask obstructionMask;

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

        if (projectilePrefab == null)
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

        FireProjectile();

        if (weaponAnimator != null)
        {
            weaponAnimator.SetTrigger(ShootHash);
        }
    }


    private void FireProjectile()
    {
        if (!aimController.HasAimPoint)
            return;

        Vector3 muzzlePosition = muzzlePoint.position;
        Vector3 targetPoint = aimController.AimPoint;

        // Namlu ile hedef arasýndaki yatay yön.
        Vector3 direction = targetPoint - muzzlePosition;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        direction.Normalize();

        // Scene View: yeþil çizgi merminin gideceði yön.
        Debug.DrawRay(
            muzzlePosition,
            direction * weaponDefinition.Range,
            Color.green,
            2f
        );

        if (TryGetMuzzleObstruction(
                out RaycastHit obstructionHit))
        {
            Debug.DrawLine(
                weaponRayOrigin.position,
                obstructionHit.point,
                Color.yellow,
                1f
            );

            return;
        }

        Projectile projectile = Instantiate(
            projectilePrefab,
            muzzlePosition,
            Quaternion.LookRotation(direction)
        );

        projectile.Initialize(
            direction,
            weaponDefinition.Damage,
            weaponDefinition.Range,
            transform
        );
    }


    private bool TryGetMuzzleObstruction(
    out RaycastHit obstructionHit)
    {
        obstructionHit = default;

        if (weaponRayOrigin == null ||
            muzzlePoint == null)
        {
            return false;
        }

        Vector3 start =
            weaponRayOrigin.position;

        Vector3 end =
            muzzlePoint.position;

        Vector3 direction =
            end - start;

        float distance =
            direction.magnitude;

        if (distance < 0.001f)
            return false;

        direction.Normalize();

        RaycastHit[] hits =
            Physics.RaycastAll(
                start,
                direction,
                distance,
                obstructionMask,
                QueryTriggerInteraction.Ignore
            );

        System.Array.Sort(
            hits,
            (a, b) =>
                a.distance.CompareTo(b.distance)
        );

        foreach (RaycastHit hit in hits)
        {
            // Kendi Player hierarchy'mize ait collider'larý geç.
            if (hit.transform.root ==
                transform.root)
            {
                continue;
            }

            obstructionHit = hit;
            return true;
        }

        return false;
    }
}