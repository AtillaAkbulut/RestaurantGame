
using UnityEngine;

public class ChoppingBoard : Interactable, IHoldInteractable
{
    [Header("References")]
    [SerializeField] private ItemSlot vegetableSlot;
    [SerializeField] private HoldInteraction choppingInteraction;

    private void Awake()
    {
        if (choppingInteraction == null)
            choppingInteraction = GetComponent<HoldInteraction>();
    }

    private void OnEnable()
    {
        if (choppingInteraction != null)
            choppingInteraction.Completed += OnChoppingCompleted;
    }

    private void OnDisable()
    {
        if (choppingInteraction != null)
        {
            choppingInteraction.Completed -= OnChoppingCompleted;
            choppingInteraction.End();
        }
    }

    public override void Interact(PlayerInteractor interactor)
    {
        PlayerCarryController carryController =
            interactor.GetComponent<PlayerCarryController>();

        if (carryController == null || vegetableSlot == null)
            return;

        if (carryController.IsCarrying)
        {
            carryController.TryGiveItem(vegetableSlot);
            return;
        }

        if (vegetableSlot.IsOccupied)
        {
            carryController.TryTakeItem(vegetableSlot);
        }
    }

    public bool CanStartHold(PlayerInteractor interactor)
    {
        if (vegetableSlot == null || !vegetableSlot.IsOccupied)
            return false;

        Carryable item = vegetableSlot.CurrentItem;

        if (item == null)
            return false;

        VegetableItem vegetable = item.GetComponent<VegetableItem>();

        return vegetable != null &&
               vegetable.CurrentState == VegetableState.Whole;
    }

    public void BeginHold(PlayerInteractor interactor)
    {
        if (!CanStartHold(interactor) || choppingInteraction == null)
            return;

        choppingInteraction.Begin();
    }

    public void EndHold(PlayerInteractor interactor)
    {
        if (choppingInteraction != null)
            choppingInteraction.End();
    }

    private void OnChoppingCompleted()
    {
        if (vegetableSlot == null || !vegetableSlot.IsOccupied)
            return;

        VegetableItem vegetable =
            vegetableSlot.CurrentItem.GetComponent<VegetableItem>();

        if (vegetable == null ||
            vegetable.CurrentState != VegetableState.Whole)
            return;

        vegetable.Chop();

        choppingInteraction.ResetProgress();
    }
}
