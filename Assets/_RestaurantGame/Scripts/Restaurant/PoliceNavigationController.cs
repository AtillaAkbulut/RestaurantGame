using UnityEngine;
using UnityEngine.AI;

public class PoliceNavigationController :
    MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private NavMeshAgent agent;

    [Header("Arrival")]
    [SerializeField]
    private float arrivalThreshold = 0.15f;

    public bool IsReady =>
        agent != null &&
        agent.enabled &&
        agent.isOnNavMesh;

    public float Speed =>
        IsReady
            ? agent.velocity.magnitude
            : 0f;

    private void Awake()
    {
        if (agent == null)
        {
            agent =
                GetComponent<NavMeshAgent>();
        }
    }

    public bool MoveTo(
        Vector3 destination)
    {
        if (!IsReady)
            return false;

        agent.isStopped = false;

        return agent.SetDestination(
            destination
        );
    }

    public void Stop()
    {
        if (!IsReady)
            return;

        agent.isStopped = true;
        agent.ResetPath();
    }

    public bool HasReachedDestination()
    {
        if (!IsReady)
            return false;

        if (agent.pathPending)
            return false;

        if (!agent.hasPath)
            return false;

        return agent.remainingDistance <=
               agent.stoppingDistance +
               arrivalThreshold;
    }
}