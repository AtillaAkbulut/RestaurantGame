using UnityEngine;

public class PlateArea : Interactable
{
    [Header("Plate")]
    [SerializeField] private Carryable cleanPlatePrefab;

    [Header("Spawn Point")]
    [SerializeField] private Transform cleanPlatePoint;

    [Header("Count")]
    [SerializeField] private int startingPlateCount = 4;

    private int cleanPlateCount;

    public int CleanPlateCount => cleanPlateCount;

    private void Awake()
    {
        cleanPlateCount = startingPlateCount;
    }

    public override void Interact(PlayerInteractor interactor)
    {
        if (cleanPlateCount <= 0)
            return;

        PlayerCarryController carryController =
            interactor.GetComponent<PlayerCarryController>();

        if (carryController == null)
            return;

        if (carryController.IsCarrying)
            return;

        Carryable plate = Instantiate(
            cleanPlatePrefab,
            cleanPlatePoint.position,
            cleanPlatePoint.rotation
        );

        DishState dishState =
            plate.GetComponent<DishState>();

        if (dishState != null)
            dishState.SetClean();

        cleanPlateCount--;

        carryController.TryPickup(plate);
    }

    public void AddCleanPlate()
    {
        cleanPlateCount++;
    }
}