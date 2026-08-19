using System.Collections.Generic;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    [SerializeField] private float defaultOrderDuration = 120f;
    [SerializeField] private OrderDrawerUI orderDrawerUI;
    private readonly List<Order> activeOrders = new();

    public IReadOnlyList<Order> ActiveOrders => activeOrders;

    private void Update()
    {
        for (int i = activeOrders.Count - 1; i >= 0; i--)
        {
            Order order = activeOrders[i];

            order.Tick(Time.deltaTime);

            if (order.Status == OrderStatus.Failed)
            {
                HandleFailedOrder(order);
            }
        }
    }

    public Order CreateOrder(
        CustomerController customer,
        ItemDefinition requestedItem)
    {
        Order order = new Order(
            customer,
            requestedItem,
            defaultOrderDuration
        );

        activeOrders.Add(order);

        orderDrawerUI?.AddOrder(order);

        return order;
    }

    public void MarkOrderTaken(Order order)
    {
        if (order == null)
            return;

        order.MarkTaken();
    }

    public void CompleteOrder(Order order)
    {
        if (order == null)
            return;

        order.Complete();

        activeOrders.Remove(order);

        orderDrawerUI?.RemoveOrder(order);
    }

    public void CancelOrder(Order order)
    {
        if (order == null)
            return;

        order.Cancel();

        activeOrders.Remove(order);

        orderDrawerUI?.RemoveOrder(order);
    }

    private void HandleFailedOrder(Order order)
    {
        activeOrders.Remove(order);

        orderDrawerUI?.RemoveOrder(order);

        if (order.Customer != null)
            order.Customer.OnOrderFailed();
    }
}