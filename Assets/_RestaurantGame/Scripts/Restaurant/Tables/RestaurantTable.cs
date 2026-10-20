using UnityEngine;

public enum TableOccupancyState
{
    Available,
    Reserved,
    Occupied
}

public class RestaurantTable : Interactable, IHoldInteractable
{

    private readonly System.Collections.Generic.List<Carryable>
        acceptedPlates = new();

    public System.Collections.Generic.IReadOnlyList<Carryable>
        AcceptedPlates => acceptedPlates;



    [Header("Customer Points")]
    [SerializeField] private Transform approachPoint;
    [SerializeField] private Transform seatPoint;

    [Header("Serving")]
    [SerializeField] private ItemSlot servingSlot1;
    [SerializeField] private ItemSlot servingSlot2;

    public ItemSlot ServingSlot => servingSlot1;

    public ItemSlot ServingSlot1 => servingSlot1;
    public ItemSlot ServingSlot2 => servingSlot2;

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

            ItemSlot targetSlot = GetEmptyServingSlot();

            if (targetSlot == null)
                return;

            bool placed =
                carryController.TryGiveItem(targetSlot);

            if (placed)
                TryValidateServedFood(targetSlot);

            return;
        }


        if (!CanTakeServingItem())
            return;

        ItemSlot sourceSlot = GetOccupiedServingSlot();

        if (sourceSlot == null)
            return;

        Carryable plate = sourceSlot.CurrentItem;

        if (plate != null &&
            acceptedPlates.Contains(plate) &&
            currentCustomer != null &&
            currentCustomer.CurrentState == CustomerState.WaitingForFood)
        {
            return;
        }

        carryController.TryTakeItem(sourceSlot);

    }


    private ItemSlot GetEmptyServingSlot()
    {
        if (servingSlot1 != null && !servingSlot1.IsOccupied)
            return servingSlot1;

        if (servingSlot2 != null && !servingSlot2.IsOccupied)
            return servingSlot2;

        return null;
    }

    private ItemSlot GetOccupiedServingSlot()
    {
        // Son yerleþtirilen tabaðý önce almayý tercih ediyoruz.
        if (servingSlot2 != null && servingSlot2.IsOccupied)
            return servingSlot2;

        if (servingSlot1 != null && servingSlot1.IsOccupied)
            return servingSlot1;

        return null;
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
        acceptedPlates.Clear();

        currentCustomer = null;
        occupancyState = TableOccupancyState.Available;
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




    private void TryValidateServedFood(ItemSlot servingSlot)
    {
        if (currentCustomer == null ||
            servingSlot == null ||
            !servingSlot.IsOccupied)
            return;

        Carryable servedPlate = servingSlot.CurrentItem;

        if (servedPlate == null)
            return;

        ItemSlot foodSlot =
            servedPlate.GetComponent<ItemSlot>();

        Carryable servedFood = null;

        if (foodSlot != null && foodSlot.IsOccupied)
            servedFood = foodSlot.CurrentItem;

        bool accepted = currentCustomer.TryReceiveFood(servedFood);

        if (accepted && !acceptedPlates.Contains(servedPlate))
        {
            acceptedPlates.Add(servedPlate);

            Debug.Log(
                $"[TABLE] Accepted plate registered. " +
                $"Count: {acceptedPlates.Count}"
            );
        }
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
        SendDirtyPlateFromSlot(servingSlot1);
        SendDirtyPlateFromSlot(servingSlot2);
    }

    private void SendDirtyPlateFromSlot(ItemSlot slot)
    {
        if (slot == null || !slot.IsOccupied)
            return;

        Carryable plate = slot.CurrentItem;

        if (plate == null)
            return;

        DishState dishState =
            plate.GetComponent<DishState>();

        if (dishState == null || !dishState.IsDirty)
            return;

        plate = slot.TakeItem();

        if (plate == null)
            return;

        if (dishwashingStation != null)
            dishwashingStation.AddDirtyPlate();

        Destroy(plate.gameObject);
    }

}