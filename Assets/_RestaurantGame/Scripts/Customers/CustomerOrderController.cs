
using System.Collections;
using UnityEngine;

public enum CustomerFoodResult
{
    None,
    Partial,
    Correct,
    Wrong
}

public class CustomerOrderController : MonoBehaviour
{
    [Header("Order UI")]
    [SerializeField] private CustomerOrderBubbleUI orderBubbleUI;

    private CustomerController customerController;
    private OrderManager orderManager;
    private Order currentOrder;

    public Order CurrentOrder => currentOrder;
    public bool HasActiveOrder => currentOrder != null;


    public Order CompletedOrder { get; private set; }


    // Eski tek yemekli kodlarla geçici uyumluluk.
    // Çoklu yemek mantýðýnda kullanýlmamalý.
    public ItemDefinition RequestedItem =>
        currentOrder != null && currentOrder.TotalCount > 0
            ? currentOrder.Items[0].Definition
            : null;

    private void Awake()
    {
        customerController = GetComponent<CustomerController>();
    }

    public void Initialize(OrderManager restaurantOrderManager)
    {
        orderManager = restaurantOrderManager;
    }

    public bool TryTakeOrder()
    {
        if (orderManager == null ||
            currentOrder != null ||
            customerController == null)
            return false;

        CompletedOrder = null;

        currentOrder =
            orderManager.CreateOrder(customerController);

        if (currentOrder == null)
            return false;

        orderManager.MarkOrderTaken(currentOrder);

        if (orderBubbleUI != null)
        {
            orderBubbleUI.Show(currentOrder.Items);

            StartCoroutine(HideOrderBubbleRoutine());
        }

        return true;
    }

    public CustomerFoodResult TryReceiveFood(
        Carryable servedFood,
        out ItemDefinition completedItem)
    {
        completedItem = null;

        if (currentOrder == null)
            return CustomerFoodResult.None;

        ItemDefinition definition =
            servedFood != null ? servedFood.Definition : null;

        bool isRequested = false;

        foreach (OrderItem item in currentOrder.Items)
        {
            if (!item.IsDelivered &&
                item.Definition == definition)
            {
                isRequested = true;
                break;
            }
        }

        bool isProperlyPrepared = false;

        if (isRequested && servedFood != null)
        {
            CookableItem cookable =
                servedFood.GetComponent<CookableItem>();

            VegetableItem vegetable =
                servedFood.GetComponent<VegetableItem>();

            if (cookable != null)
            {
                isProperlyPrepared =
                    cookable.CurrentState == CookingState.Cooked;
            }
            else if (vegetable != null)
            {
                isProperlyPrepared =
                    vegetable.CurrentState == VegetableState.Chopped;
            }
        }

        if (!isRequested || !isProperlyPrepared)
        {
            Debug.Log(
                $"[ORDER WRONG] {name} | " +
                $"Received: {(definition != null ? definition.ItemName : "None")}"
            );

            CancelCurrentOrder();
            return CustomerFoodResult.Wrong;
        }

        currentOrder.TryDeliver(definition);

        Debug.Log(
            $"[FOOD DELIVERED] {name} | " +
            $"{definition.ItemName} | " +
            $"{currentOrder.DeliveredCount}/{currentOrder.TotalCount}"
        );

        if (!currentOrder.IsFullyDelivered)
            return CustomerFoodResult.Partial;


        Order completedOrder = currentOrder;

        orderManager.CompleteOrder(completedOrder);

        CompletedOrder = completedOrder;
        currentOrder = null;

        completedItem = definition;


        Debug.Log($"[ORDER COMPLETED] {name}");

        return CustomerFoodResult.Correct;
    }

    public void HandleOrderFailed()
    {
        currentOrder = null;
        HideBubble();
    }

    public void CancelCurrentOrder()
    {
        if (currentOrder != null)
        {
            orderManager?.CancelOrder(currentOrder);
            currentOrder = null;
        }

        HideBubble();
    }

    public void HideBubble()
    {
        if (orderBubbleUI != null)
            orderBubbleUI.Hide();
    }

    private IEnumerator HideOrderBubbleRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        HideBubble();
    }
}
