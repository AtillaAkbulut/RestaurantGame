using UnityEngine;
using UnityEngine.AI;

public class EnemyNavigationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 10f;

    private float defaultStoppingDistance;

    public NavMeshAgent Agent => agent;

    public bool IsReady =>
        agent != null &&
        agent.enabled &&
        agent.isOnNavMesh;

    public bool IsMoving =>
        IsReady &&
        agent.velocity.sqrMagnitude > 0.01f;

    private void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (agent == null)
            return;

        agent.updateRotation = false;

        defaultStoppingDistance =
            agent.stoppingDistance;
    }

    public void MoveTo(
        Vector3 destination,
        float stoppingDistance)
    {
        if (!IsReady)
            return;

        agent.stoppingDistance =
            stoppingDistance;

        agent.isStopped = false;

        agent.SetDestination(destination);
    }

    public bool MoveToValidated(
        Vector3 destination,
        float stoppingDistance,
        float sampleRadius,
        out Vector3 navPosition)
    {
        navPosition = destination;

        if (!IsReady)
            return false;

        if (!NavMesh.SamplePosition(
                destination,
                out NavMeshHit navHit,
                sampleRadius,
                agent.areaMask))
        {
            return false;
        }

        NavMeshPath path =
            new NavMeshPath();

        if (!agent.CalculatePath(
                navHit.position,
                path))
        {
            return false;
        }

        if (path.status !=
            NavMeshPathStatus.PathComplete)
        {
            return false;
        }

        navPosition = navHit.position;

        agent.stoppingDistance =
            stoppingDistance;

        agent.isStopped = false;
        agent.ResetPath();
        agent.SetPath(path);

        return true;
    }

    public void MoveToDefault(
        Vector3 destination)
    {
        MoveTo(
            destination,
            defaultStoppingDistance
        );
    }

    public void Stop()
    {
        if (!IsReady)
            return;

        agent.isStopped = true;
        agent.ResetPath();
    }

    public void DisableAgent()
    {
        if (agent == null ||
            !agent.enabled)
        {
            return;
        }

        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        agent.enabled = false;
    }

    public void RotateTowardsMovement()
    {
        if (!IsReady)
            return;

        Vector3 direction =
            agent.velocity;

        direction.y = 0f;

        if (direction.sqrMagnitude <
            0.01f)
        {
            return;
        }

        Quaternion targetRotation =
            Quaternion.LookRotation(
                direction.normalized
            );

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed *
                Time.deltaTime
            );
    }

    public void RotateTowards(
        Vector3 position)
    {
        Vector3 direction =
            position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude <
            0.001f)
        {
            return;
        }

        Quaternion targetRotation =
            Quaternion.LookRotation(
                direction.normalized
            );

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed *
                Time.deltaTime
            );
    }

    public bool HasReached(
        Vector3 position,
        float distance)
    {
        if (!IsReady)
            return false;

        if (agent.pathPending)
            return false;

        return Vector3.Distance(
            transform.position,
            position
        ) <= distance;
    }
}