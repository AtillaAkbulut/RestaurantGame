using UnityEngine;

public class BloodEvidence :
    Interactable,
    IHoldInteractable
{
    [Header("References")]
    [SerializeField]
    private HoldInteraction cleaningInteraction;

    private CrimeEvidenceManager evidenceManager;
    private void Awake()
    {
        if (cleaningInteraction == null)
        {
            cleaningInteraction =
                GetComponent<HoldInteraction>();
        }

        evidenceManager =
            FindFirstObjectByType<CrimeEvidenceManager>();

        evidenceManager?.RegisterBlood(this);
    }

    private void OnEnable()
    {
        if (cleaningInteraction != null)
        {
            cleaningInteraction.Completed +=
                OnCleaningCompleted;
        }
    }

    private void OnDisable()
    {
        if (cleaningInteraction != null)
        {
            cleaningInteraction.Completed -=
                OnCleaningCompleted;
        }
    }

    public override void Interact(
        PlayerInteractor interactor)
    {
        // Normal press interaction yok.
        // Temizlik hold E ile yapýlacak.
    }

    public bool CanStartHold(
        PlayerInteractor interactor)
    {
        return cleaningInteraction != null;
    }

    public void BeginHold(
        PlayerInteractor interactor)
    {
        if (cleaningInteraction == null)
            return;

        cleaningInteraction.Begin();
    }

    public void EndHold(
        PlayerInteractor interactor)
    {
        if (cleaningInteraction == null)
            return;

        cleaningInteraction.End();
    }

    private void OnCleaningCompleted()
    {
        evidenceManager?.UnregisterBlood(this);

        if (cleaningInteraction != null)
        {
            cleaningInteraction.ResetProgress();
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        evidenceManager?.UnregisterBlood(this);
    }
}