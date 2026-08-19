using UnityEngine;

public class Counter : Interactable
{
    [SerializeField] private ItemSlot[] counterSlots;

    public override void Interact(PlayerInteractor interactor)
    {
        PlayerCarryController carryController =
            interactor.GetComponent<PlayerCarryController>();

        if (carryController == null)
            return;

        if (carryController.IsCarrying)
        {
            TryPlaceHeldItem(interactor, carryController);
            return;
        }

        TryTakeItem(interactor, carryController);
    }

    private void TryPlaceHeldItem(
        PlayerInteractor interactor,
        PlayerCarryController carryController)
    {
        Carryable heldItem = carryController.CurrentItem;

        if (heldItem == null)
            return;

        // Önce counter üzerindeki container itemlara bak.
        // Örneðin: elde Steak var, Counter'da boþ Plate var.
        ItemSlot containerSlot =
            FindClosestCompatibleContainerSlot(
                interactor.transform.position,
                heldItem
            );

        if (containerSlot != null)
        {
            carryController.TryGiveItem(containerSlot);
            return;
        }

        // Container uygun deðilse itemý doðrudan Counter'a koymayý dene.
        ItemSlot counterSlot =
            FindClosestEmptyCounterSlot(
                interactor.transform.position,
                heldItem
            );

        if (counterSlot == null)
            return;

        carryController.TryGiveItem(counterSlot);
    }

    private void TryTakeItem(
        PlayerInteractor interactor,
        PlayerCarryController carryController)
    {
        ItemSlot closestOccupiedSlot =
            FindClosestOccupiedCounterSlot(
                interactor.transform.position
            );

        if (closestOccupiedSlot == null)
            return;

        carryController.TryTakeItem(closestOccupiedSlot);
    }

    private ItemSlot FindClosestEmptyCounterSlot(
        Vector3 playerPosition,
        Carryable item)
    {
        ItemSlot bestSlot = null;
        float closestDistance = float.MaxValue;

        foreach (ItemSlot slot in counterSlots)
        {
            if (slot == null)
                continue;

            if (!slot.CanAccept(item))
                continue;

            float distance =
                Vector3.Distance(
                    playerPosition,
                    slot.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                bestSlot = slot;
            }
        }

        return bestSlot;
    }

    private ItemSlot FindClosestOccupiedCounterSlot(
        Vector3 playerPosition)
    {
        ItemSlot bestSlot = null;
        float closestDistance = float.MaxValue;

        foreach (ItemSlot slot in counterSlots)
        {
            if (slot == null || !slot.IsOccupied)
                continue;

            float distance =
                Vector3.Distance(
                    playerPosition,
                    slot.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                bestSlot = slot;
            }
        }

        return bestSlot;
    }

    private ItemSlot FindClosestCompatibleContainerSlot(
        Vector3 playerPosition,
        Carryable heldItem)
    {
        ItemSlot bestContainerSlot = null;
        float closestDistance = float.MaxValue;

        foreach (ItemSlot counterSlot in counterSlots)
        {
            if (counterSlot == null || !counterSlot.IsOccupied)
                continue;

            Carryable counterItem =
                counterSlot.CurrentItem;

            if (counterItem == null)
                continue;

            ItemSlot containerSlot =
                counterItem.GetComponent<ItemSlot>();

            if (containerSlot == null)
                continue;

            if (!containerSlot.CanAccept(heldItem))
                continue;

            float distance =
                Vector3.Distance(
                    playerPosition,
                    counterSlot.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                bestContainerSlot = containerSlot;
            }
        }

        return bestContainerSlot;
    }
}