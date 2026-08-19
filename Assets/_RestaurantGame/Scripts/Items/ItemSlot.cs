using UnityEngine;

public class ItemSlot : MonoBehaviour
{
    [Header("Slot")]
    [SerializeField] private ItemSlotType slotType;

    [Header("Placement")]
    [SerializeField] private Transform itemPoint;

    private Carryable currentItem;

    public ItemSlotType SlotType => slotType;
    public bool IsOccupied => currentItem != null;
    public Carryable CurrentItem => currentItem;

    public bool CanAccept(Carryable item)
    {
        if (item == null)
            return false;

        if (IsOccupied)
            return false;

        return item.Definition.CanBePlacedIn(slotType);
    }

    public bool TryPlace(Carryable item)
    {
        if (!CanAccept(item))
            return false;

        currentItem = item;
        item.AttachToSlot(itemPoint);

        return true;
    }

    public Carryable TakeItem()
    {
        if (!IsOccupied)
            return null;

        Carryable item = currentItem;
        currentItem = null;

        return item;
    }
}