
public class OrderItem
{
    public ItemDefinition Definition { get; }
    public bool IsDelivered { get; private set; }

    public OrderItem(ItemDefinition definition)
    {
        Definition = definition;
    }

    public void MarkDelivered()
    {
        IsDelivered = true;
    }
}
