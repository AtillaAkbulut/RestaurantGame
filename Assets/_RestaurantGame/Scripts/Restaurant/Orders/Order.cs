public enum OrderStatus
{
    WaitingForPickup,
    WaitingForFood,
    Completed,
    Failed,
    Cancelled
}

public class Order
{
    public CustomerController Customer { get; }
    public ItemDefinition RequestedItem { get; }

    public float RemainingTime { get; private set; }
    public OrderStatus Status { get; private set; }

    public Order(
        CustomerController customer,
        ItemDefinition requestedItem,
        float duration)
    {
        Customer = customer;
        RequestedItem = requestedItem;
        RemainingTime = duration;

        Status = OrderStatus.WaitingForPickup;
    }

    public void MarkTaken()
    {
        if (Status != OrderStatus.WaitingForPickup)
            return;

        Status = OrderStatus.WaitingForFood;
    }

    public void Tick(float deltaTime)
    {
        if (Status != OrderStatus.WaitingForFood)
            return;

        RemainingTime -= deltaTime;

        if (RemainingTime <= 0f)
        {
            RemainingTime = 0f;
            Status = OrderStatus.Failed;
        }
    }

    public void Complete()
    {
        if (Status != OrderStatus.WaitingForFood)
            return;

        Status = OrderStatus.Completed;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Completed ||
            Status == OrderStatus.Failed ||
            Status == OrderStatus.Cancelled)
            return;

        Status = OrderStatus.Cancelled;
    }
}