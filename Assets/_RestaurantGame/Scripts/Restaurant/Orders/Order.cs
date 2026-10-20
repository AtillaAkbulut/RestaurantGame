using System.Collections.Generic;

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

    private readonly List<OrderItem> items = new();

    public IReadOnlyList<OrderItem> Items => items;
    public int TotalCount => items.Count;

    public int DeliveredCount
    {
        get
        {
            int count = 0;

            foreach (OrderItem item in items)
            {
                if (item.IsDelivered)
                    count++;
            }

            return count;
        }
    }

    public bool IsFullyDelivered =>
        TotalCount > 0 && DeliveredCount == TotalCount;

    public int TotalPrice
    {
        get
        {
            int total = 0;

            foreach (OrderItem item in items)
                total += item.Definition.SellPrice;

            return total;
        }
    }

    public float RemainingTime { get; private set; }
    public OrderStatus Status { get; private set; }

    public Order(
        CustomerController customer,
        IReadOnlyList<ItemDefinition> requestedItems,
        float duration)
    {
        Customer = customer;
        RemainingTime = duration;
        Status = OrderStatus.WaitingForPickup;

        foreach (ItemDefinition definition in requestedItems)
        {
            if (definition != null)
                items.Add(new OrderItem(definition));
        }
    }

    public void MarkTaken()
    {
        if (Status == OrderStatus.WaitingForPickup)
            Status = OrderStatus.WaitingForFood;
    }

    public bool TryDeliver(ItemDefinition definition)
    {
        if (Status != OrderStatus.WaitingForFood)
            return false;

        foreach (OrderItem item in items)
        {
            if (item.IsDelivered || item.Definition != definition)
                continue;

            item.MarkDelivered();
            return true;
        }

        return false;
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
        if (Status == OrderStatus.WaitingForFood &&
            IsFullyDelivered)
        {
            Status = OrderStatus.Completed;
        }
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