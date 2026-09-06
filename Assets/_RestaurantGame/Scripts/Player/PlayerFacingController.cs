using UnityEngine;

public class PlayerFacingController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerAimController aimController;
    [SerializeField] private PlayerEquipmentController equipmentController;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 15f;

    private void FixedUpdate()
    {
        Vector3 targetDirection =
            GetTargetFacingDirection();

        if (targetDirection.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(
                targetDirection,
                Vector3.up
            );

        Quaternion newRotation =
            Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );

        rb.MoveRotation(newRotation);
    }

    private Vector3 GetTargetFacingDirection()
    {
        if (equipmentController != null &&
            equipmentController.IsWeaponMode)
        {
            return aimController != null
                ? aimController.AimDirection
                : Vector3.zero;
        }

        return playerController != null
            ? playerController.MoveDirection
            : Vector3.zero;
    }
}