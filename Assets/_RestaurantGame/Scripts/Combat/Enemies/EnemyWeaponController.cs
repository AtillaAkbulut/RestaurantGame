using UnityEngine;

public class EnemyWeaponController : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponDefinition weaponDefinition;

    [Header("References")]
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Animator weaponAnimator;

    [Header("Hit Detection")]
    [SerializeField] private LayerMask hitMask;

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

        return Time.time >= nextFireTime;
    }

    public bool TryFire(Transform target)
    {
        if (weaponDefinition == null)
        {
            
            return false;
        }

        if (muzzlePoint == null)
        {
            
            return false;
        }

        if (target == null)
        {
            
            return false;
        }

        if (Time.time < nextFireTime)
        {
            return false;
        }

        

        nextFireTime =
            Time.time + weaponDefinition.FireInterval;

        FireHitscan(target);

        if (weaponAnimator != null)
            weaponAnimator.SetTrigger(ShootHash);

        return true;
    }

    private void FireHitscan(Transform target)
    {
        if (target == null)
            return;

        if (muzzlePoint == null)
            return;

        // Player'ýn gerçek collider'ýný bul.
        Collider targetCollider =
            target.GetComponentInChildren<Collider>();

        Vector3 targetPoint;

        if (targetCollider != null)
        {
            // Tahmini yükseklik yerine gerçek collider merkezi.
            targetPoint = targetCollider.bounds.center;
        }
        else
        {
            targetPoint = target.position;
        }

        Vector3 direction =
            targetPoint - muzzlePoint.position;

        float distance = direction.magnitude;

        if (distance <= 0.001f)
            return;

        direction.Normalize();

        float maxDistance = Mathf.Min(
            distance + 1f,
            weaponDefinition.Range
        );

        Debug.DrawRay(
            muzzlePoint.position,
            direction * maxDistance,
            Color.red,
            1f
        );

        RaycastHit[] hits = Physics.RaycastAll(
            muzzlePoint.position,
            direction,
            maxDistance,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        System.Array.Sort(
            hits,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        foreach (RaycastHit hit in hits)
        {
            // Enemy kendi collider / hierarchy'sine çarpýyorsa geç.
            if (hit.transform.root == transform.root)
                continue;

            

            HealthComponent health =
                hit.collider.GetComponentInParent<HealthComponent>();

            if (health != null)
            {
                

                health.TakeDamage(
                    weaponDefinition.Damage
                );
            }

            // Ýlk gerçek objede mermi durur.
            return;
        }

        
    }
}