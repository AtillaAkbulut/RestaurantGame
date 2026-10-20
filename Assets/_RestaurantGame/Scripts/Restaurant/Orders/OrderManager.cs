
using System.Collections.Generic;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    [Header("Order Settings")]
    [SerializeField] private float defaultOrderDuration = 120f;

    [Range(0f, 1f)]
    [SerializeField] private float twoFoodChance = 0.5f;

    [Header("Available Foods")]
    [SerializeField] private ItemDefinition[] availableFoods;

    [Header("UI")]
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
                HandleFailedOrder(order);
        }
    }

    public Order CreateOrder(CustomerController customer)
    {
        if (customer == null ||
            availableFoods == null ||
            availableFoods.Length == 0)
            return null;

        List<ItemDefinition> validFoods = new();

        foreach (ItemDefinition food in availableFoods)
        {
            if (food != null)
                validFoods.Add(food);
        }

        if (validFoods.Count == 0)
            return null;

        int foodCount =
            Random.value < twoFoodChance ? 2 : 1;

        List<ItemDefinition> requestedFoods = new();

        for (int i = 0; i < foodCount; i++)
        {
            int index = Random.Range(0, validFoods.Count);
            requestedFoods.Add(validFoods[index]);
        }

        Order order = new Order(
            customer,
            requestedFoods,
            defaultOrderDuration
        );

        activeOrders.Add(order);
        orderDrawerUI?.AddOrder(order);

        Debug.Log(
            $"[ORDER CREATED] {customer.name} | " +
            $"{string.Join(", ", requestedFoods.ConvertAll(f => f.ItemName))}"
        );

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

        if (order.Status != OrderStatus.Completed)
            return;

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
