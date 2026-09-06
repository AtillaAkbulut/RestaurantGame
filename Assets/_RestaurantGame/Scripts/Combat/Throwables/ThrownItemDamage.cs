using System.Collections;
using UnityEngine;

public class ThrownItemDamage : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Carryable carryable;
    [SerializeField] private Collider itemCollider;

    private bool isThrown;
    private bool hasDealtDamage;

    private GameObject throwOwner;
    private Collider[] ownerColliders;

    private void Awake()
    {
        if (carryable == null)
            carryable = GetComponent<Carryable>();

        if (itemCollider == null)
            itemCollider = GetComponent<Collider>();
    }

    public void ActivateThrow(GameObject owner)
    {
        isThrown = true;
        hasDealtDamage = false;

        throwOwner = owner;

        IgnoreOwnerCollision();

        StartCoroutine(
            RestoreOwnerCollisionRoutine()
        );
    }

    public void DeactivateThrow()
    {
        isThrown = false;
        hasDealtDamage = false;
        throwOwner = null;
    }

    private void IgnoreOwnerCollision()
    {
        if (throwOwner == null ||
            itemCollider == null)
            return;

        ownerColliders =
            throwOwner.GetComponentsInChildren<Collider>();

        foreach (Collider ownerCollider in ownerColliders)
        {
            if (ownerCollider == null)
                continue;

            Physics.IgnoreCollision(
                itemCollider,
                ownerCollider,
                true
            );
        }
    }

    private IEnumerator RestoreOwnerCollisionRoutine()
    {
        yield return new WaitForSeconds(0.25f);

        if (itemCollider == null ||
            ownerColliders == null)
            yield break;

        foreach (Collider ownerCollider in ownerColliders)
        {
            if (ownerCollider == null)
                continue;

            Physics.IgnoreCollision(
                itemCollider,
                ownerCollider,
                false
            );
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isThrown)
            return;

        if (hasDealtDamage)
            return;

        // Fýrlatan kiþiye asla damage verme.
        if (throwOwner != null &&
            collision.transform.root.gameObject ==
            throwOwner.transform.root.gameObject)
        {
            return;
        }

        if (carryable == null ||
            carryable.Definition == null)
        {
            return;
        }

        HealthComponent health =
            collision.collider
                .GetComponentInParent<HealthComponent>();

        if (health != null)
        {
            health.TakeDamage(
                carryable.Definition.ThrowDamage
            );

            hasDealtDamage = true;
        }

        // Owner dýþýndaki ilk gerçek çarpýþmadan sonra
        // projectile damage kapanýr.
        isThrown = false;
    }
}