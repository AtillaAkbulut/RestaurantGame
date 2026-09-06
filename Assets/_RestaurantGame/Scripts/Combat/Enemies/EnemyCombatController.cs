using UnityEngine;

public class EnemyCombatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private EnemyWeaponController weaponController;

    [Header("Combat")]
    [SerializeField]
    private float preferredCombatRange = 5f;

    [Header("Line Of Sight")]
    [SerializeField]
    private Transform eyePoint;

    [SerializeField]
    private LayerMask lineOfSightMask = ~0;

    private Transform target;
    private Collider targetCollider;

    public Transform Target => target;

    public float PreferredCombatRange =>
        preferredCombatRange;

    public bool HasTarget =>
        target != null;

    private void Awake()
    {
        if (weaponController == null)
        {
            weaponController =
                GetComponent<EnemyWeaponController>();
        }
    }

    public bool FindPlayer()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            ClearTarget();
            return false;
        }

        target = player.transform;

        targetCollider =
            player.GetComponentInChildren<Collider>();

        return true;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        targetCollider =
            newTarget != null
                ? newTarget.GetComponentInChildren<Collider>()
                : null;
    }

    public void ClearTarget()
    {
        target = null;
        targetCollider = null;
    }

    public float GetDistanceToTarget()
    {
        if (target == null)
            return float.MaxValue;

        return Vector3.Distance(
            transform.position,
            target.position
        );
    }

    public bool IsWithinPreferredRange()
    {
        return GetDistanceToTarget() <=
               preferredCombatRange;
    }

    public bool HasLineOfSight()
    {
        if (target == null ||
            eyePoint == null)
        {
            return false;
        }

        Vector3 targetPoint =
            target.position;

        if (targetCollider != null)
        {
            targetPoint =
                targetCollider.bounds.center;
        }

        Vector3 direction =
            targetPoint - eyePoint.position;

        float distance =
            direction.magnitude;

        if (distance <= 0.001f)
            return true;

        direction.Normalize();

        RaycastHit[] hits =
            Physics.RaycastAll(
                eyePoint.position,
                direction,
                distance + 0.5f,
                lineOfSightMask,
                QueryTriggerInteraction.Ignore
            );

        System.Array.Sort(
            hits,
            (a, b) =>
                a.distance.CompareTo(
                    b.distance
                )
        );

        foreach (RaycastHit hit in hits)
        {
            // Enemy'nin kendi collider'larýný geç.
            if (hit.transform.root ==
                transform.root)
            {
                continue;
            }

            // Ýlk gerçek hit target ise LOS açýk.
            if (hit.transform.root ==
                target.root)
            {
                return true;
            }

            // Ýlk gerçek hit baþka objeyse engel var.
            return false;
        }

        return false;
    }

    public bool TryFire()
    {
        if (!HasLineOfSight())
            return false;

        FireAtTarget();

        return true;
    }

    public void DisableWeapon()
    {
        if (weaponController != null)
        {
            weaponController.SetEnabled(false);
        }
    }

    public void FireAtTarget()
    {
        if (target == null ||
            weaponController == null)
        {
            return;
        }

        weaponController.TryFire(target);
    }
}