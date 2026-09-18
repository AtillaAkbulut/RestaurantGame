using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 20f;

    [Header("Collision")]
    [SerializeField] private float hitRadius = 0.05f;
    [SerializeField] private LayerMask hitMask = ~0;

    private Vector3 direction;

    private float damage;
    private float maxDistance;
    private float travelledDistance;

    private Transform ownerRoot;

    private bool initialized;

    public void Initialize(
        Vector3 shootDirection,
        float projectileDamage,
        float projectileRange,
        Transform owner)
    {
        direction =
            shootDirection.normalized;

        damage =
            projectileDamage;

        maxDistance =
            projectileRange;

        ownerRoot =
            owner != null
                ? owner.root
                : null;

        travelledDistance = 0f;

        initialized = true;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation =
                Quaternion.LookRotation(
                    direction
                );
        }
    }

    private void Update()
    {
        if (!initialized)
            return;

        float moveDistance =
            speed * Time.deltaTime;

        Vector3 start =
            transform.position;

        if (TryHit(
                start,
                moveDistance,
                out RaycastHit hit))
        {
            transform.position =
                hit.point;

            HandleHit(hit);

            return;
        }

        transform.position +=
            direction * moveDistance;

        travelledDistance +=
            moveDistance;

        if (travelledDistance >=
            maxDistance)
        {
            Destroy(gameObject);
        }
    }

    private bool TryHit(
        Vector3 origin,
        float distance,
        out RaycastHit validHit)
    {
        validHit = default;

        RaycastHit[] hits =
            Physics.SphereCastAll(
                origin,
                hitRadius,
                direction,
                distance,
                hitMask,
                QueryTriggerInteraction.Ignore
            );

        if (hits.Length == 0)
            return false;

        System.Array.Sort(
            hits,
            (a, b) =>
                a.distance.CompareTo(
                    b.distance
                )
        );

        foreach (RaycastHit hit in hits)
        {
            if (ownerRoot != null &&
                hit.transform.root ==
                ownerRoot)
            {
                continue;
            }

            if (ownerRoot != null && ownerRoot.CompareTag("Enemy") && hit.transform.root.CompareTag("Enemy"))
            {
                Destroy(gameObject);
                continue;
            }

            validHit = hit;
            return true;
        }

        return false;
    }

    private void HandleHit(
        RaycastHit hit)
    {
        HealthComponent health =
            hit.collider
                .GetComponentInParent<HealthComponent>();

        if (health != null)
        {
            health.TakeDamage(
                damage
            );
        }

        Destroy(gameObject);
    }
}