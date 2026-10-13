using UnityEngine;
using UnityEngine.AI;

public class CustomerNavigationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;

    [Header("Movement")]
    [SerializeField] private float arrivalDistance = 0.15f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 10f;

    private Vector3 currentDestination;
    private bool hasDestination;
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

        if (agent != null)
            agent.updateRotation = false;
    }

    public void MoveTo(Vector3 destination)
    {
        if (!IsReady)
            return;

        currentDestination = destination;
        hasDestination = true;

        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void Stop()
    {
        if (!IsReady)
            return;

        agent.isStopped = true;

        if (agent.hasPath)
            agent.ResetPath();

        hasDestination = false;
    }

    public bool HasReachedDestination()
    {
        if (!IsReady)
            return false;

        if (!hasDestination)
            return false;

        if (agent.pathPending)
            return false;

        float distance =
            Vector3.Distance(
                transform.position,
                currentDestination
            );

        Debug.Log(
            $"Root-Agent: {Vector3.Distance(transform.position, agent.nextPosition):F2}, " +
            $"Root-Target: {Vector3.Distance(transform.position, currentDestination):F2}, " +
            $"Agent-Target: {Vector3.Distance(agent.nextPosition, currentDestination):F2}, " +
            $"Remaining: {agent.remainingDistance:F2}, " +
            $"Path: {agent.pathStatus}"
        );

        if (distance > arrivalDistance)
            return false;

        hasDestination = false;

        return true;
    }

    public void RotateTowardsMovement()
    {
        if (!IsReady)
            return;

        Vector3 direction = agent.velocity;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction.normalized);

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
    }

    public void EnableAgent()
    {
        if (agent == null)
            return;

        if (!agent.enabled)
            agent.enabled = true;
    }

    public void DisableAgent()
    {
        if (agent == null || !agent.enabled)
            return;

        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;

            if (agent.hasPath)
                agent.ResetPath();
        }

        hasDestination = false;

        agent.enabled = false;
    }
}