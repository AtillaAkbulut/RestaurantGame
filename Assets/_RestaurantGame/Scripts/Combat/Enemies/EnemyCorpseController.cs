using UnityEngine;

public class EnemyCorpseController : Interactable
{
    [Header("References")]
    [SerializeField]
    private GameObject corpseInteractionObject;
    [SerializeField]
    private Collider corpseEvidenceCollider;

    [SerializeField]
    private Rigidbody corpseRigidbody;

    [SerializeField]
    private Collider corpsePhysicalCollider;

    [Header("Carry Pose")]
    [SerializeField]
    private Vector3 carryPositionOffset;

    [SerializeField]
    private Vector3 carryRotationOffset;

    [Header("Blood Evidence")]
    [SerializeField]
    private BloodEvidence bloodPrefab;

    private CrimeEvidenceManager evidenceManager;

    private bool hasSpawnedBlood;

    private bool isCorpse;
    private bool isBeingCarried;

    public bool IsCorpse => isCorpse;
    public bool IsBeingCarried => isBeingCarried;




    private void Awake()
    {
        evidenceManager =
            FindFirstObjectByType<CrimeEvidenceManager>();

        if (corpseRigidbody == null)
        {
            corpseRigidbody =
                GetComponent<Rigidbody>();
        }

        isCorpse = false;
        isBeingCarried = false;

        if (corpseInteractionObject != null)
        {
            corpseInteractionObject.SetActive(false);
        }

        if (corpsePhysicalCollider != null)
        {
            corpsePhysicalCollider.enabled = false;
        }

        if (corpseEvidenceCollider != null)
        {
            corpseEvidenceCollider.enabled = false;
        }

        if (corpseRigidbody != null)
        {
            corpseRigidbody.isKinematic = true;
            corpseRigidbody.useGravity = false;
        }
    }

    public void ActivateCorpse()
    {
        if (isCorpse)
            return;

        isCorpse = true;

        SetInteractionActive(true);

        if (corpseEvidenceCollider != null)
        {
            corpseEvidenceCollider.enabled = true;
        }

        evidenceManager?.RegisterCorpse(this);
    }

    private void OnDestroy()
    {
        evidenceManager?.UnregisterCorpse(this);
    }

    public override void Interact(
        PlayerInteractor interactor)
    {
        if (!isCorpse)
            return;

        if (isBeingCarried)
            return;

        if (interactor == null)
            return;

        PlayerCorpseCarryController
            corpseCarryController =
                interactor.GetComponentInParent<
                    PlayerCorpseCarryController>();

        if (corpseCarryController == null)
            return;

        corpseCarryController.TryPickupCorpse(
            this
        );
    }

    private void SpawnBloodIfNeeded()
    {
        if (hasSpawnedBlood)
            return;

        if (bloodPrefab == null)
            return;

        hasSpawnedBlood = true;

        Vector3 spawnPosition =
            transform.position;

        Quaternion spawnRotation =
            Quaternion.Euler(
                0f,
                Random.Range(0f, 360f),
                0f
            );

        Instantiate(
            bloodPrefab,
            spawnPosition,
            spawnRotation
        );
    }

    public void AttachToPlayer(
        Transform carryPoint)
    {
        if (!isCorpse ||
            isBeingCarried ||
            carryPoint == null)
        {
            return;
        }

        SpawnBloodIfNeeded();

        isBeingCarried = true;

        SetInteractionActive(false);

        if (corpseRigidbody != null)
        {
            // Sadece dynamic durumdaysa velocity yazabiliriz.
            if (!corpseRigidbody.isKinematic)
            {
                corpseRigidbody.linearVelocity =
                    Vector3.zero;

                corpseRigidbody.angularVelocity =
                    Vector3.zero;
            }

            corpseRigidbody.isKinematic = true;
            corpseRigidbody.useGravity = false;
        }

        if (corpsePhysicalCollider != null)
        {
            corpsePhysicalCollider.enabled =
                false;
        }



        transform.SetParent(
            carryPoint
        );

        transform.localPosition =
            carryPositionOffset;

        transform.localRotation =
            Quaternion.Euler(
                carryRotationOffset
            );
    }

    public void DropCorpse(
        Vector3 position)
    {
        if (!isCorpse ||
            !isBeingCarried)
        {
            return;
        }

        transform.SetParent(
            null,
            true
        );

        transform.position =
            position;

        isBeingCarried = false;

        if (corpsePhysicalCollider != null)
        {
            corpsePhysicalCollider.enabled =
                true;
        }

        if (corpseRigidbody != null)
        {
            corpseRigidbody.isKinematic =
                false;

            corpseRigidbody.useGravity =
                true;

            corpseRigidbody.linearVelocity =
                Vector3.zero;

            corpseRigidbody.angularVelocity =
                Vector3.zero;
        }

        SetInteractionActive(true);
    }

    private void SetInteractionActive(
        bool active)
    {
        if (corpseInteractionObject != null)
        {
            corpseInteractionObject.SetActive(
                active
            );
        }
    }
}