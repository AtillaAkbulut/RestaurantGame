using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;

    private static readonly int MoveSpeedHash =
        Animator.StringToHash("MoveSpeed");

    private void Update()
    {
        if (animator == null)
            return;

        float speed = 0f;

        if (agent != null && agent.enabled)
        {
            speed = agent.velocity.magnitude;
        }

        animator.SetFloat(
            MoveSpeedHash,
            speed
        );
    }
}