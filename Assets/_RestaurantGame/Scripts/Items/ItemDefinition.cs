using UnityEngine;

public enum ItemSlotType
{
    None,
    Stove,
    Pan,
    Plate,
    Counter,
    Table
}

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "Restaurant Game/Items/Item Definition"
)]
public class ItemDefinition : ScriptableObject
{
    [SerializeField] private string itemName;
    [SerializeField] private Sprite icon;

    [Header("Placement")]
    [SerializeField] private ItemSlotType[] allowedSlotTypes;

    [SerializeField] private int sellPrice;

    public int SellPrice => sellPrice;

    public string ItemName => itemName;
    public Sprite Icon => icon;

    public bool CanBePlacedIn(ItemSlotType slotType)
    {
        foreach (ItemSlotType allowedType in allowedSlotTypes)
        {
            if (allowedType == slotType)
                return true;
        }

        return false;
    }
}