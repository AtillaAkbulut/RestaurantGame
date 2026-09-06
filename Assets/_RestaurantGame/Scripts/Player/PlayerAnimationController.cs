using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerCarryController carryController;

    private static readonly int MoveAmountHash =
        Animator.StringToHash("MoveAmount");

    private static readonly int IsCarryingHash =
        Animator.StringToHash("IsCarrying");

    private static readonly int IsWeaponEquippedHash =
        Animator.StringToHash("IsWeaponEquipped");


    private void Update()
    {
        animator.SetFloat(
            MoveAmountHash,
            playerController.MoveAmount
        );

        animator.SetBool(
            IsCarryingHash,
            carryController.IsCarrying
        );
    }

    public void SetWeaponEquipped(bool equipped)
    {
        animator.SetBool(
            IsWeaponEquippedHash,
            equipped
        );
    }
}