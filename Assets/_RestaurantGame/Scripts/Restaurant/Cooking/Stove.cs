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
        // Stove boþsa eldeki itemý stove slotuna vermeyi dene.
        if (!panSlot.IsOccupied)
        {
            carryController.TryGiveItem(panSlot);
            return;
        }

        // Stove'da Pan varsa,
        // Pan'ýn içindeki FoodSlot'a item koymayý dene.
        Carryable pan = panSlot.CurrentItem;

        ItemSlot panFoodSlot = pan.GetComponent<ItemSlot>();

        if (panFoodSlot == null)
            return;

        carryController.TryGiveItem(panFoodSlot);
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