using UnityEngine;

public class Stove : Interactable
{
    [SerializeField] private ItemSlot panSlot;

    private CookableItem heatedItem;
    private void Update()
    {
        ApplyHeatToPanItem();
    }

    public override void Interact(PlayerInteractor interactor)
    {
        PlayerCarryController carryController =
            interactor.GetComponent<PlayerCarryController>();

        if (carryController == null)
            return;

        if (carryController.IsCarrying)
        {
            TryPlaceHeldItem(carryController);
            return;
        }

        TryTakeFromStove(carryController);
    }


    private void TryPlaceHeldItem(PlayerCarryController carryController)
    {
        if (!panSlot.IsOccupied)
        {
            carryController.TryGiveItem(panSlot);
            return;
        }

        Carryable pan = panSlot.CurrentItem;
        ItemSlot panFoodSlot = pan.GetComponent<ItemSlot>();

        if (panFoodSlot == null)
            return;

        Carryable heldItem = carryController.CurrentItem;

        bool placed = carryController.TryGiveItem(panFoodSlot);

        if (!placed || heldItem == null)
            return;

        EggVisual eggVisual = heldItem.GetComponent<EggVisual>();

        if (eggVisual != null)
            eggVisual.CrackEgg();
    }


    private void TryTakeFromStove(PlayerCarryController carryController)
    {
        if (!panSlot.IsOccupied)
            return;

        Carryable pan = panSlot.CurrentItem;

        ItemSlot panFoodSlot = pan.GetComponent<ItemSlot>();

        // Pan doluysa önce içindeki yemeði al.
        if (panFoodSlot != null && panFoodSlot.IsOccupied)
        {
            carryController.TryTakeItem(panFoodSlot);
            return;
        }

        // Pan boþsa Pan'ý al.
        carryController.TryTakeItem(panSlot);
    }

    private void ApplyHeatToPanItem()
    {
        CookableItem currentCookable = GetCurrentCookableItem();

        // Isýtýlan item deðiþtiyse eski item artýk ýsý almýyor.
        if (heatedItem != currentCookable)
        {
            if (heatedItem != null)
                heatedItem.SetHeating(false);

            heatedItem = currentCookable;

            if (heatedItem != null)
                heatedItem.SetHeating(true);
        }

        if (heatedItem == null)
            return;

        heatedItem.ApplyHeat(Time.deltaTime);
    }

    private CookableItem GetCurrentCookableItem()
    {
        if (!panSlot.IsOccupied)
            return null;

        Carryable pan = panSlot.CurrentItem;

        ItemSlot panFoodSlot = pan.GetComponent<ItemSlot>();

        if (panFoodSlot == null || !panFoodSlot.IsOccupied)
            return null;

        Carryable foodItem = panFoodSlot.CurrentItem;

        return foodItem.GetComponent<CookableItem>();
    }
}