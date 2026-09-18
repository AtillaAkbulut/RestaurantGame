using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private PlayerCarryController carryController;
    [SerializeField] private PlayerEquipmentController equipmentController;
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private PlayerCorpseCarryController corpseCarryController;

    private Vector2 moveInput;
    private Vector3 moveDirection;

    public Vector3 MoveDirection => moveDirection;
    public float MoveAmount => moveInput.magnitude;

    private void Awake()
    {
        if (carryController == null)
            carryController = GetComponent<PlayerCarryController>();

        if (equipmentController == null)
            equipmentController = GetComponent<PlayerEquipmentController>();

        if (weaponController == null)
            weaponController = GetComponent<WeaponController>();

    }

    private void Reset()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        // Kameranýn yukarý/aþaðý açýsýný movement'a katmýyoruz.
        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        moveDirection =
            cameraForward * moveInput.y +
            cameraRight * moveInput.x;

        if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();

        Vector3 targetPosition =
            rb.position +
            moveDirection * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(targetPosition);
    }

    public void OnWeaponSlot(InputValue value)
    {
        if (!value.isPressed)
            return;

        equipmentController.SwitchToWeapon();
    }

    public void OnCarrySlot(InputValue value)
    {
        if (!value.isPressed)
            return;

        equipmentController.SwitchToCarry();
    }

    public void OnFire(InputValue value)
    {
        if (!value.isPressed)
            return;

        if (equipmentController == null ||
            !equipmentController.IsWeaponMode)
        {
            return;
        }

        if (weaponController == null)
            return;

        weaponController.TryFire();
    }
    public void OnDrop(
    InputValue value)
    {
        if (!value.isPressed)
            return;

        if (corpseCarryController != null &&
            corpseCarryController.IsCarryingCorpse)
        {
            corpseCarryController.DropCorpse();
            return;
        }

        if (carryController != null)
        {
            carryController.DropCurrentItem();
        }
    }

    public void OnThrow(InputValue value)
    {
        if (!value.isPressed)
            return;

        if (equipmentController == null ||
            !equipmentController.IsCarryMode)
        {
            return;
        }

        if (carryController == null ||
            !carryController.IsCarrying)
        {
            return;
        }

        Vector3 throwDirection = transform.forward;

        throwDirection.y = 0f;

        carryController.ThrowCurrentItem(
            throwDirection.normalized
        );
    }
}