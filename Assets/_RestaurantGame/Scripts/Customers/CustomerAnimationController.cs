using UnityEngine;
using UnityEngine.AI;

public class CustomerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;

    private static readonly int MoveSpeedHash =
        Animator.StringToHash("MoveSpeed");

    private static readonly int IsSeatedHash =
        Animator.StringToHash("IsSeated");

    private static readonly int StandUpHash =
        Animator.StringToHash("StandUp");

    private static readonly int IsEatingHash =
        Animator.StringToHash("IsEating");

    private static readonly int WrongOrderHash =
        Animator.StringToHash("WrongOrder");

    private void Update()
    {
        float moveSpeed = 0f;

        if (agent != null && agent.enabled)
            moveSpeed = agent.velocity.magnitude;

        animator.SetFloat(MoveSpeedHash, moveSpeed);
    }

    public void SetSeated(bool seated)
    {
        animator.SetBool(IsSeatedHash, seated);
    }

    public void PlayStandUp()
    {
        animator.SetBool(IsSeatedHash, false);
        animator.SetTrigger(StandUpHash);
    }

    

    public void SetEating(bool eating)
    {
        animator.SetBool(IsEatingHash, eating);
    }

    

    public void PlayWrongOrderReaction()
    {
        animator.SetTrigger(WrongOrderHash);
    }
}