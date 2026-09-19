using UnityEngine;

public class PoliceVisionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform eyePoint;

    [Header("Vision")]
    [SerializeField] private float viewDistance = 7f;

    [Range(0f, 180f)]
    [SerializeField] private float viewAngle = 70f;

    [Header("Detection")]
    [SerializeField] private LayerMask evidenceMask;
    [SerializeField] private LayerMask obstructionMask;

    [Header("Debug")]
    [SerializeField] private bool drawVisionGizmos = true;


    public Transform EyePoint => eyePoint;
    public float ViewDistance => viewDistance;
    public float ViewAngle => viewAngle;

    public bool TryFindEvidence(
        out MonoBehaviour evidence)
    {
        evidence = null;

        if (eyePoint == null)
            return false;

        Collider[] hits = Physics.OverlapSphere(
            eyePoint.position,
            viewDistance,
            evidenceMask,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider hit in hits)
        {
            if (hit == null)
                continue;

            MonoBehaviour foundEvidence =
                GetEvidenceFromCollider(hit);

            if (foundEvidence == null)
                continue;

            Vector3 targetPoint =
                hit.bounds.center;

            Vector3 direction =
                targetPoint - eyePoint.position;

            float distance =
                direction.magnitude;

            if (distance <= 0.001f)
                continue;

            direction.Normalize();

            // Önce vision cone.
            float angle =
                Vector3.Angle(
                    eyePoint.forward,
                    direction
                );

            if (angle > viewAngle * 0.5f)
                continue;

            // Sonra gerçek line of sight.
            if (!HasLineOfSight(
                    hit,
                    targetPoint,
                    distance))
            {
                continue;
            }

            evidence = foundEvidence;
            return true;
        }

        return false;
    }

    private MonoBehaviour GetEvidenceFromCollider(
        Collider hit)
    {
        BloodEvidence blood =
            hit.GetComponentInParent<BloodEvidence>();

        if (blood != null)
            return blood;

        EnemyCorpseController corpse =
            hit.GetComponentInParent<
                EnemyCorpseController>();

        if (corpse != null &&
            corpse.IsCorpse)
        {
            return corpse;
        }

        return null;
    }

    private bool HasLineOfSight(
        Collider targetCollider,
        Vector3 targetPoint,
        float distance)
    {
        Vector3 direction =
            targetPoint - eyePoint.position;

        direction.Normalize();

        if (!Physics.Raycast(
                eyePoint.position,
                direction,
                out RaycastHit hit,
                distance,
                obstructionMask,
                QueryTriggerInteraction.Ignore))
        {
            // Arada obstruction yok.
            return true;
        }

        // Raycast doðrudan evidence collider'ýna
        // çarptýysa evidence görünür.
        if (hit.collider == targetCollider)
            return true;

        MonoBehaviour hitEvidence =
            GetEvidenceFromCollider(
                hit.collider
            );

        MonoBehaviour targetEvidence =
            GetEvidenceFromCollider(
                targetCollider
            );

        return hitEvidence != null &&
               hitEvidence == targetEvidence;
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawVisionGizmos ||
            eyePoint == null)
        {
            return;
        }

        Gizmos.DrawWireSphere(
            eyePoint.position,
            viewDistance
        );

        Vector3 leftDirection =
            Quaternion.Euler(
                0f,
                -viewAngle * 0.5f,
                0f
            ) * eyePoint.forward;

        Vector3 rightDirection =
            Quaternion.Euler(
                0f,
                viewAngle * 0.5f,
                0f
            ) * eyePoint.forward;

        Gizmos.DrawRay(
            eyePoint.position,
            leftDirection * viewDistance
        );

        Gizmos.DrawRay(
            eyePoint.position,
            rightDirection * viewDistance
        );
    }
}