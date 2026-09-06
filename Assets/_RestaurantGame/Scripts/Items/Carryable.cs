using UnityEngine;

public class Carryable : Interactable
{
    [Header("Item")]
    [SerializeField] private ItemDefinition itemDefinition;

    [Header("Carry Pose")]
    [SerializeField] private Vector3 carryPositionOffset;
    [SerializeField] private Vector3 carryRotationOffset;

    private Rigidbody rb;
    private Collider itemCollider;

    public ItemDefinition Definition => itemDefinition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        itemCollider = GetComponent<Collider>();
    }

    public override void Interact(PlayerInteractor interactor)
    {
        PlayerCarryController carryController =
            interactor.GetComponent<PlayerCarryController>();

        if (carryController == null)
            return;

        carryController.TryPickup(this);
    }

    public void AttachToCarryPoint(Transform carryPoint)
    {
        PrepareForAttachment();

        transform.SetParent(carryPoint);

        transform.localPosition = carryPositionOffset;
        transform.localRotation =
            Quaternion.Euler(carryRotationOffset);

        ThrownItemDamage thrownDamage =
            GetComponent<ThrownItemDamage>();

        if (thrownDamage != null)
            thrownDamage.DeactivateThrow();
    }

    public void AttachToSlot(Transform slotPoint)
    {
        PrepareForAttachment();

        transform.SetParent(slotPoint);

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        rb.isKinematic = true;
        rb.useGravity = false;

        itemCollider.enabled = false;
    }

    public void Drop(Vector3 position)
    {
        transform.SetParent(null);
        transform.position = position;

        rb.useGravity = true;
        itemCollider.enabled = true;
        rb.isKinematic = false;
    }

    private void PrepareForAttachment()
    {
        rb.isKinematic = true;
        itemCollider.enabled = false;
    }

    public void Throw(
    Vector3 direction,
    GameObject throwOwner)
    {
        transform.SetParent(null);

        if (itemCollider != null)
            itemCollider.enabled = true;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.AddForce(
                direction * itemDefinition.ThrowForce,
                ForceMode.Impulse
            );
        }

        ThrownItemDamage thrownDamage =
            GetComponent<ThrownItemDamage>();

        if (thrownDamage != null)
        {
            thrownDamage.ActivateThrow(
                throwOwner
            );
        }
    }
}