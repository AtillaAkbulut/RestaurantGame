using System.Collections;
using UnityEngine;

public enum CustomerFoodResult
{
    None,
    Correct,
    Wrong
}

public class CustomerOrderController : MonoBehaviour
{
    [Header("Order")]
    [SerializeField] private ItemDefinition requestedItem;

    [Header("Order UI")]
    [SerializeField] private CustomerOrderBubbleUI orderBubbleUI;

    private CustomerController customerController;
    private OrderManager orderManager;
    private Order currentOrder;

    public Order CurrentOrder =>
        currentOrder;

    public ItemDefinition RequestedItem =>
        requestedItem;

    public bool HasActiveOrder =>
        currentOrder != null;

    private void Awake()
    {
        customerController =
            GetComponent<CustomerController>();
    }

    public void Initialize(
        OrderManager restaurantOrderManager)
    {
        orderManager =
            restaurantOrderManager;
    }

    public bool TryTakeOrder()
    {
        if (orderManager == null)
            return false;

        if (requestedItem == null)
            return false;

        if (currentOrder != null)
            return false;

        if (customerController == null)
            return false;

        currentOrder =
            orderManager.CreateOrder(
                customerController,
                requestedItem
            );

        if (currentOrder == null)
            return false;

        orderManager.MarkOrderTaken(
            currentOrder
        );

        if (orderBubbleUI != null)
        {
            orderBubbleUI.Show(
                requestedItem.Icon
            );

            StartCoroutine(
                HideOrderBubbleRoutine()
            );
        }

        return true;
    }

    public CustomerFoodResult TryReceiveFood(
        ItemDefinition servedItem,
        out ItemDefinition completedItem)
    {
        completedItem = null;

        if (currentOrder == null)
            return CustomerFoodResult.None;

        if (servedItem != currentOrder.RequestedItem)
        {
            CancelCurrentOrder();

            return CustomerFoodResult.Wrong;
        }

        Order completedOrder =
            currentOrder;

        currentOrder = null;

        if (orderManager != null)
        {
            orderManager.CompleteOrder(
                completedOrder
            );
        }

        completedItem =
            completedOrder.RequestedItem;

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
            if (orderManager != null)
            {
                orderManager.CancelOrder(
                    currentOrder
                );
            }

            currentOrder = null;
        }

        HideBubble();
    }

    public void HideBubble()
    {
        if (orderBubbleUI != null)
        {
            orderBubbleUI.Hide();
        }
    }

    private IEnumerator HideOrderBubbleRoutine()
    {
        yield return new WaitForSeconds(
            1.5f
        );

        HideBubble();
    }
}