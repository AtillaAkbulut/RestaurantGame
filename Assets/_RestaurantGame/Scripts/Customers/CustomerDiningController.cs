using System.Collections;
using UnityEngine;

public class CustomerDiningController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CustomerAnimationController animationController;
    [SerializeField] private CustomerTableController tableController;

    [Header("Eating")]
    [SerializeField] private float eatingDuration = 5f;

    [Header("Payment")]
    [SerializeField] private bool paysForFood = true;

    private Wallet wallet;

    private void Awake()
    {
        if (animationController == null)
        {
            animationController =
                GetComponent<CustomerAnimationController>();
        }

        if (tableController == null)
        {
            tableController =
                GetComponent<CustomerTableController>();
        }
    }

    public void Initialize(
        Wallet restaurantWallet)
    {
        wallet = restaurantWallet;
    }

    public IEnumerator DiningRoutine(
        ItemDefinition orderedItem)
    {
        if (animationController != null)
        {
            animationController.SetEating(true);
        }

        yield return new WaitForSeconds(
            eatingDuration
        );

        if (animationController != null)
        {
            animationController.SetEating(false);
        }

        FinishEating();

        ProcessPayment(
            orderedItem
        );
    }

    public void StopEatingAnimation()
    {
        if (animationController != null)
        {
            animationController.SetEating(false);
        }
    }

    private void FinishEating()
    {
        if (tableController == null)
            return;

        RestaurantTable table =
            tableController.CurrentTable;

        if (table == null)
            return;

        ItemSlot servingSlot =
            table.ServingSlot;

        if (servingSlot == null ||
            !servingSlot.IsOccupied)
        {
            return;
        }

        Carryable plate =
            servingSlot.CurrentItem;

        if (plate == null)
            return;

        ItemSlot foodSlot =
            plate.GetComponent<ItemSlot>();

        if (foodSlot != null &&
            foodSlot.IsOccupied)
        {
            Carryable food =
                foodSlot.TakeItem();

            if (food != null)
            {
                Destroy(
                    food.gameObject
                );
            }
        }

        DishState dishState =
            plate.GetComponent<DishState>();

        if (dishState != null)
        {
            dishState.SetDirty();
        }

        table.SetDirty(true);
    }

    private void ProcessPayment(
        ItemDefinition orderedItem)
    {
        if (!paysForFood)
            return;

        if (wallet == null)
            return;

        if (orderedItem == null)
            return;

        wallet.AddMoney(
            orderedItem.SellPrice
        );
    }
}