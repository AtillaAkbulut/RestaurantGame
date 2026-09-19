using UnityEngine;

public class PoliceAnimationController :
    MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private PoliceNavigationController navigation;

    private static readonly int MoveSpeedHash =
        Animator.StringToHash("MoveSpeed");

    private void Update()
    {
        if (animator == null ||
            navigation == null)
        {
            return;
        }

        animator.SetFloat(
            MoveSpeedHash,
            navigation.Speed
        );
    }
}