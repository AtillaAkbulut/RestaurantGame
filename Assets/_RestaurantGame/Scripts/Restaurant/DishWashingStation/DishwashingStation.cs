using UnityEngine;

public class DishwashingStation : Interactable, IHoldInteractable
{
    [Header("Points")]
    [SerializeField] private Transform dirtyPlatePoint;

    [Header("Cleaning")]
    [SerializeField] private HoldInteraction washingInteraction;

    [Header("Plate Output")]
    [SerializeField] private PlateArea plateArea;

    [Header("Counts")]
    [SerializeField] private int dirtyPlateCount;

    public int DirtyPlateCount => dirtyPlateCount;

    private void Awake()
    {
        dirtyPlateCount = 0;
    }

    private void OnEnable()
    {
        if (washingInteraction != null)
        {
            washingInteraction.Completed += OnWashingCompleted;
        }
    }

    private void OnDisable()
    {
        if (washingInteraction != null)
        {
            washingInteraction.Completed -= OnWashingCompleted;
        }
    }

    public override void Interact(PlayerInteractor interactor)
    {
        // Normal press interaction yok.
        // Bu station sadece hold interaction ile çalýþýyor.
    }

    public bool CanStartHold(PlayerInteractor interactor)
    {
        return dirtyPlateCount > 0;
    }

    public void BeginHold(PlayerInteractor interactor)
    {
        if (washingInteraction == null)
            return;

        if (dirtyPlateCount <= 0)
            return;

        washingInteraction.Begin();
    }

    public void EndHold(PlayerInteractor interactor)
    {
        if (washingInteraction == null)
            return;

        washingInteraction.End();
    }

    public void AddDirtyPlate()
    {
        dirtyPlateCount++;
    }

    private void OnWashingCompleted()
    {
        if (washingInteraction == null)
            return;

        if (dirtyPlateCount <= 0)
        {
            washingInteraction.End();
            return;
        }

        dirtyPlateCount--;

        if (plateArea != null)
        {
            plateArea.AddCleanPlate();
        }

        // Son dirty plate de yýkandýysa hold'u durdur.
        if (dirtyPlateCount <= 0)
        {
            washingInteraction.End();
        }

        // Hâlâ dirty plate varsa hiçbir þey yapmýyoruz.
        // HoldInteraction repeatWhileHeld sayesinde
        // otomatik olarak 0'dan sonraki tabaða baþlayacak.
    }
}