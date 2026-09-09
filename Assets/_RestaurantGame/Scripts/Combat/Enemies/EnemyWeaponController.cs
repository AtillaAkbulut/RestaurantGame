using UnityEngine;

public class EnemyWeaponController : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponDefinition weaponDefinition;

    [Header("References")]
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Animator weaponAnimator;
    [SerializeField] private Projectile projectilePrefab;

    [Header("Accuracy")]
    [SerializeField] private float spreadAngle = 3f;

    private float nextFireTime;

    private static readonly int ShootHash =
        Animator.StringToHash("Shoot");


    private bool weaponEnabled = true;

    public void SetEnabled(bool enabled)
    {
        weaponEnabled = enabled;
    }
    public bool CanFire()
    {
        if (!weaponEnabled)
            return false;

        if (weaponDefinition == null)
            return false;

        if (muzzlePoint == null)
            return false;

        if (projectilePrefab == null)
            return false;

        return Time.time >= nextFireTime;
    }

    public bool TryFire(
    Transform target)
    {
        if (!CanFire())
            return false;

        if (target == null)
            return false;

        nextFireTime =
            Time.time +
            weaponDefinition.FireInterval;

        FireProjectile(
            target
        );

        if (weaponAnimator != null)
        {
            weaponAnimator.SetTrigger(
                ShootHash
            );
        }

        return true;
    }

    private void FireProjectile(
    Transform target)
    {
        Collider targetCollider =
            target.GetComponentInChildren<Collider>();

        Vector3 targetPoint =
            targetCollider != null
                ? targetCollider.bounds.center
                : target.position;

        Vector3 direction =
            targetPoint -
            muzzlePoint.position;

        direction.y = 0f;

        if (direction.sqrMagnitude <
            0.001f)
        {
            return;
        }

        direction.Normalize();

        direction =
            ApplySpread(
                direction
            );

        Projectile projectile =
            Instantiate(
                projectilePrefab,
                muzzlePoint.position,
                Quaternion.LookRotation(
                    direction
                )
            );

        projectile.Initialize(
            direction,
            weaponDefinition.Damage,
            weaponDefinition.Range,
            transform
        );
    }

    private Vector3 ApplySpread(
    Vector3 direction)
    {
        float angle =
            Random.Range(
                -spreadAngle,
                spreadAngle
            );

        return Quaternion.Euler(
            0f,
            angle,
            0f
        ) * direction;
    }
}