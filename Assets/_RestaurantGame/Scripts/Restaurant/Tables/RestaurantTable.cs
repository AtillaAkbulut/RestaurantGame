using UnityEngine;

public enum TableOccupancyState
{
    Available,
    Reserved,
    Occupied
}

public class RestaurantTable : Interactable, IHoldInteractable
{
    [Header("Customer Points")]
    [SerializeField] private Transform approachPoint;
    [SerializeField] private Transform seatPoint;

    [Header("Serving")]
    [SerializeField] private ItemSlot servingSlot;

    [Header("Cleaning")]
    [SerializeField] private HoldInteraction cleaningInteraction;

    private TableOccupancyState occupancyState =
        TableOccupancyState.Available;

    [SerializeField] private bool isDirty;

    [Header("Dishwashing")]
    [SerializeField] private DishwashingStation dishwashingStation;

    private CustomerController currentCustomer;

    public Transform ApproachPoint => approachPoint;
    public Transform SeatPoint => seatPoint;

    public ItemSlot ServingSlot => servingSlot;

    public TableOccupancyState OccupancyState =>
        occupancyState;

    public bool IsDirty => isDirty;

    public bool IsAvailable =>
        occupancyState == TableOccupancyState.Available;

    public bool HasCustomer =>
        currentCustomer != null;

    public CustomerController CurrentCustomer =>
        currentCustomer;


    private void Awake()
    {
        if (cleaningInteraction == null)
            cleaningInteraction = GetComponent<HoldInteraction>();
    }

    private void OnEnable()
    {
        if (cleaningInteraction != null)
            cleaningInteraction.Completed += OnCleaningCompleted;
    }

    private void OnDisable()
    {
        if (cleaningInteraction != null)
            cleaningInteraction.Completed -= OnCleaningCompleted;
    }
    public override void Interact(PlayerInteractor interactor)
    {
        PlayerCarryController carryController =
            interactor.GetComponent<PlayerCarryController>();

        if (carryController == null)
            return;

        if (carryController.IsCarrying)
        {
            if (!CanPlaceServingItem())
                return;

            bool placed =
                carryController.TryGiveItem(servingSlot);

            if (placed)
                TryValidateServedFood();

            return;
        }

        if (servingSlot.IsOccupied)
        {
            if (!CanTakeServingItem())
                return;

            carryController.TryTakeItem(servingSlot);
        }
    }

    public bool TryReserve(CustomerController customer)
    {
        if (customer == null)
            return false;

        if (!IsAvailable)
            return false;

        currentCustomer = customer;
        occupancyState =
            TableOccupancyState.Reserved;

        return true;
    }

    public void MarkOccupied(CustomerController customer)
    {
        if (customer != currentCustomer)
            return;

        occupancyState =
            TableOccupancyState.Occupied;
    }

    public void ReleaseCustomer()
    {
        currentCustomer = null;
        occupancyState =
            TableOccupancyState.Available;
    }

    public void SetDirty(bool dirty)
    {
        isDirty = dirty;
    }

    private bool CanPlaceServingItem()
    {
        if (currentCustomer == null)
            return true;

        return currentCustomer.CurrentState ==
               CustomerState.WaitingForFood;
    }

    private bool CanTakeServingItem()
    {
        if (currentCustomer == null)
            return true;

        return currentCustomer.CurrentState !=
               CustomerState.Eating;
    }

    private void TryValidateServedFood()
    {
        if (currentCustomer == null)
            return;

        if (!servingSlot.IsOccupied)
            return;

        Carryable servedPlate =
            servingSlot.CurrentItem;

        if (servedPlate == null)
            return;

        ItemDefinition servedFoodDefinition = null;

        ItemSlot foodSlot =
            servedPlate.GetComponent<ItemSlot>();

        if (foodSlot != null &&
            foodSlot.IsOccupied)
        {
            Carryable foodItem =
                foodSlot.CurrentItem;

            if (foodItem != null)
                servedFoodDefinition =
                    foodItem.Definition;
        }

        currentCustomer.TryReceiveFood(
            servedFoodDefinition
        );
    }

    public bool CanStartHold(PlayerInteractor interactor)
    {
        return IsDirty;
    }

    public void BeginHold(PlayerInteractor interactor)
    {
        if (!IsDirty)
            return;

        if (cleaningInteraction == null)
            return;

        cleaningInteraction.Begin();
    }

    public void EndHold(PlayerInteractor interactor)
    {
        if (cleaningInteraction == null)
            return;

        cleaningInteraction.End();
    }

    private void OnCleaningCompleted()
    {
        if (!IsDirty)
            return;

        SendDirtyPlateToDishwashing();

        SetDirty(false);

        cleaningInteraction.ResetProgress();
    }

    private void SendDirtyPlateToDishwashing()
    {
        if (servingSlot == null || !servingSlot.IsOccupied)
            return;

        Carryable plate = servingSlot.CurrentItem;

        if (plate == null)
            return;

        DishState dishState =
            plate.GetComponent<DishState>();

        if (dishState == null || !dishState.IsDirty)
            return;

        plate = servingSlot.TakeItem();

        if (plate == null)
            return;

        if (dishwashingStation != null)
            dishwashingStation.AddDirtyPlate();

        Destroy(plate.gameObject);
    }
}