using UnityEngine;

public class PlayerCarryController : MonoBehaviour
{
    [SerializeField] private Transform carryPoint;
    [SerializeField] private Transform dropPoint;

    [SerializeField] private PlayerEquipmentController equipmentController;

    [SerializeField]
    private PlayerCorpseCarryController corpseCarryController;

    private Carryable currentItem;

    public bool IsCarrying => currentItem != null;
    public Carryable CurrentItem => currentItem;

    public void TryPickup(
    Carryable item)
    {
        if (item == null)
            return;

        if (equipmentController != null &&
            equipmentController.IsWeaponMode)
        {
            return;
        }

        if (corpseCarryController != null &&
            corpseCarryController.IsCarryingCorpse)
        {
            corpseCarryController.DropCorpse();
        }

        if (currentItem != null)
        {
            DropCurrentItem();
        }

        currentItem = item;

        currentItem.AttachToCarryPoint(
            carryPoint
        );
    }

    public bool TryGiveItem(ItemSlot targetSlot)
    {
        if (targetSlot == null)
            return false;

        if (currentItem == null)
            return false;

        if (!targetSlot.CanAccept(currentItem))
            return false;

        Carryable itemToGive = currentItem;

        if (!targetSlot.TryPlace(itemToGive))
            return false;

        currentItem = null;
        return true;
    }

    public bool TryTakeItem(
    ItemSlot sourceSlot)
    {
        if (sourceSlot == null)
            return false;

        if (currentItem != null)
            return false;

        if (!sourceSlot.IsOccupied)
            return false;

        if (corpseCarryController != null &&
            corpseCarryController.IsCarryingCorpse)
        {
            corpseCarryController.DropCorpse();
        }

        Carryable item =
            sourceSlot.TakeItem();

        if (item == null)
            return false;

        currentItem = item;

        currentItem.AttachToCarryPoint(
            carryPoint
        );

        return true;
    }

    public void DropCurrentItem()
    {
        if (currentItem == null)
            return;

        Carryable itemToDrop = currentItem;
        currentItem = null;

        itemToDrop.Drop(dropPoint.position);
    }

    public void ThrowCurrentItem(Vector3 direction)
    {
        if (currentItem == null)
            return;

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.y = 0f;
        direction.Normalize();

        Carryable itemToThrow = currentItem;
        currentItem = null;

        itemToThrow.Throw(
            direction,
            gameObject
        );
    }
}