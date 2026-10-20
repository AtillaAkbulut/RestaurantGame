//CUSTOMER CONTROLLER

using System;
using System.Collections;
using UnityEngine;

public enum CustomerState
{
    FindingTable,
    WaitingForTable,
    WalkingToTable,

    Sitting,
    Seated,

    WaitingForCleanTable,
    WaitingForOrder,
    WaitingForFood,
    Eating,
    ReactingToWrongOrder,

    StandingUp,
    Leaving,
    Fleeing
}

public class CustomerController : Interactable
{
    [Header("References")]
    [SerializeField] private CustomerAnimationController animationController;
    [SerializeField]
    private CustomerNavigationController navigation;
    [SerializeField]
    private CustomerTableController tableController;
    [SerializeField]
    private CustomerOrderController orderController;
    [SerializeField]
    private CustomerDiningController diningController;

    [Header("Wrong Order")]
    [SerializeField] private float wrongOrderReactionDuration = 1.5f;

    private CustomerManager customerManager;

    public event Action<CustomerController, CustomerResult>
    ResultReported;

    private bool hasReportedResult;

    public bool HasReportedResult => hasReportedResult;

    private void ReportResult(CustomerResult result)
    {
        if (hasReportedResult)
            return;

        hasReportedResult = true;

        ResultReported?.Invoke(this, result);
    }


    public Order CurrentOrder =>
        orderController != null
            ? orderController.CurrentOrder
            : null;


    private float tableSearchTimer;

    private Transform exitPoint;

    private CustomerState currentState;

    public CustomerState CurrentState => currentState;

    public void Initialize(
    RestaurantTableRegistry registry,
    Transform restaurantExit,
    OrderManager restaurantOrderManager,
    Wallet restaurantWallet)
    {
        exitPoint =
            restaurantExit;

        tableController?.Initialize(
            registry
        );

        orderController?.Initialize(
            restaurantOrderManager
        );

        diningController?.Initialize(
            restaurantWallet
        );

        FindTable();
    }

    private void Awake()
    {

        if (diningController == null)
        {
            diningController = 
                GetComponent<CustomerDiningController>();
        }

        if (orderController == null)
        {
            orderController =
                GetComponent<CustomerOrderController>();
        }

        if (tableController == null)
        {
            tableController =
                GetComponent<CustomerTableController>();
        }

        if (navigation == null)
        {
            navigation =
                GetComponent<CustomerNavigationController>();
        }

        customerManager =
            FindFirstObjectByType<CustomerManager>();

        if (customerManager != null)
        {
            customerManager.RegisterCustomer(this);
        }
    }

    private void Update()
    {
        switch (currentState)
        {
            case CustomerState.WaitingForTable:
                UpdateWaitingForTable();
                break;

            case CustomerState.WalkingToTable:
                navigation?.RotateTowardsMovement();
                CheckTableArrival();
                break;

            case CustomerState.Leaving:
                navigation?.RotateTowardsMovement();
                CheckExitArrival();
                break;

            case CustomerState.Fleeing:
                navigation?.RotateTowardsMovement();
                CheckExitArrival();
                break;
        }
    }


    public void FleeRestaurant()
    {
        if (currentState == CustomerState.Fleeing ||
            currentState == CustomerState.Leaving)
        {
            return;
        }

        bool needsStandUp =
            currentState == CustomerState.Sitting ||
            currentState == CustomerState.Seated ||
            currentState == CustomerState.WaitingForCleanTable ||
            currentState == CustomerState.WaitingForOrder ||
            currentState == CustomerState.WaitingForFood ||
            currentState == CustomerState.Eating ||
            currentState == CustomerState.ReactingToWrongOrder;

        // Eating / wrong order / dirty-table coroutine gibi eski
        // customer davranýþlarý raid baþladýktan sonra devam etmesin.
        StopAllCoroutines();

        diningController?.StopEatingAnimation();

        orderController?.CancelCurrentOrder();

        ReportResult(CustomerResult.FledEncounter);

        tableController?.ReleaseTable();

        currentState =
            CustomerState.Fleeing;

        StartCoroutine(
            FleeRoutine(needsStandUp)
        );
    }

    private IEnumerator FleeRoutine(bool needsStandUp)
    {
        if (needsStandUp)
        {
            Vector3 startPosition =
                transform.position;

            Vector3 targetPosition =
                tableController != null
                    ? tableController.SitStartPosition
                    : transform.position;

            Quaternion startRotation =
                transform.rotation;

            Quaternion baseRotation =
                tableController != null
                    ? tableController.SitStartRotation
                    : transform.rotation;

            Quaternion targetRotation =
                baseRotation *
                Quaternion.Euler(0f, -90f, 0f);

            if (animationController != null)
            {
                animationController.PlayStandUp();
            }

            float standDuration =
                tableController != null
                    ? tableController.StandUpAnimationDuration
                    : 1f;

            float elapsed = 0f;

            while (elapsed < standDuration)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.Clamp01(
                    elapsed / standDuration
                );

                t = Mathf.SmoothStep(
                    0f,
                    1f,
                    t
                );

                transform.position =
                    Vector3.Lerp(
                        startPosition,
                        targetPosition,
                        t
                    );

                transform.rotation =
                    Quaternion.Slerp(
                        startRotation,
                        targetRotation,
                        t
                    );

                yield return null;
            }

            transform.position =
                targetPosition;

            transform.rotation =
                targetRotation;
        }

        yield return null;

        if (navigation == null)
            yield break;

        navigation.EnableAgent();

        yield return null;

        if (!navigation.IsReady)
            yield break;

        currentState =
            CustomerState.Fleeing;

        if (exitPoint != null)
        {
            navigation.MoveTo(
                exitPoint.position
            );
        }
    }
    private void FindTable()
    {
        if (tableController == null)
        {
            EnterWaitingForTable();
            return;
        }

        if (!tableController.TryFindTable())
        {
            EnterWaitingForTable();
            return;
        }

        currentState =
            CustomerState.WalkingToTable;

        tableController.MoveToCurrentTable();
    }

    private void EnterWaitingForTable()
    {
        currentState =
            CustomerState.WaitingForTable;

        tableSearchTimer = 0f;

        navigation?.Stop();
    }

    private void UpdateWaitingForTable()
    {
        tableSearchTimer +=
            Time.deltaTime;

        float interval =
            tableController != null
                ? tableController.TableSearchInterval
                : 0.5f;

        if (tableSearchTimer < interval)
            return;

        tableSearchTimer = 0f;

        FindTable();
    }

    private void CheckTableArrival()
    {
        if (currentState !=
            CustomerState.WalkingToTable)
        {
            return;
        }

        if (tableController == null ||
            !tableController.HasReachedTable())
        {
            return;
        }

        StartCoroutine(
            SitAtTableRoutine()
        );
    }

    private IEnumerator SitAtTableRoutine()
    {
        currentState =
            CustomerState.Sitting;

        if (tableController != null)
        {
            yield return
                tableController.SitRoutine();
        }

        if (tableController != null &&
            tableController.IsCurrentTableDirty())
        {
            currentState =
                CustomerState.WaitingForCleanTable;

            StartCoroutine(
                WaitForCleanTableRoutine()
            );

            yield break;
        }

        currentState =
            CustomerState.WaitingForOrder;
    }

    private IEnumerator WaitForCleanTableRoutine()
    {
        currentState =
            CustomerState.WaitingForCleanTable;

        float remainingTime =
            tableController != null
                ? tableController.DirtyTablePatience
                : 30f;

        while (remainingTime > 0f)
        {
            if (tableController == null ||
                !tableController.HasTable)
            {
                yield break;
            }

            if (!tableController.IsCurrentTableDirty())
            {
                currentState =
                    CustomerState.WaitingForOrder;

                yield break;
            }

            remainingTime -= Time.deltaTime;

            yield return null;
        }

        StartCoroutine(
            DirtyTableTimeoutRoutine()
        );
    }

    private IEnumerator DirtyTableTimeoutRoutine()
    {
        currentState =
            CustomerState.ReactingToWrongOrder;

        animationController.PlayWrongOrderReaction();

        yield return new WaitForSeconds(
            wrongOrderReactionDuration
        );

        ReportResult(CustomerResult.DirtyTableTimeout);
        StartCoroutine(StandUpRoutine());
    }

    public override void Interact(
    PlayerInteractor interactor)
    {
        if (currentState !=
            CustomerState.WaitingForOrder)
        {
            return;
        }

        if (orderController == null)
            return;

        if (!orderController.TryTakeOrder())
            return;

        currentState =
            CustomerState.WaitingForFood;
    }  

    private IEnumerator StandUpRoutine()
    {
        currentState =
            CustomerState.StandingUp;

        if (tableController != null)
        {
            yield return
                tableController.StandUpRoutine();

            tableController.ReleaseTable();
        }

        currentState =
            CustomerState.Leaving;

        navigation?.EnableAgent();

        yield return null;

        if (navigation != null &&
            navigation.IsReady &&
            exitPoint != null)
        {
            navigation.MoveTo(
                exitPoint.position
            );
        }
    }

    private void CheckExitArrival()
    {
        if (navigation == null ||
            !navigation.IsReady)
        {
            return;
        }

        if (!navigation.HasReachedDestination())
            return;

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (customerManager != null)
        {
            customerManager.UnregisterCustomer(this);
        }

        tableController?.ReleaseTable();
    }

    public void OnOrderFailed()
    {
        if (currentState !=
            CustomerState.WaitingForFood)
        {
            return;
        }

        orderController?.HandleOrderFailed();

        ReportResult(CustomerResult.OrderFailed);

        StartCoroutine(
            StandUpRoutine()
        );
    }



    public bool TryReceiveFood(Carryable servedFood)
    {
        if (currentState != CustomerState.WaitingForFood)
            return false;

        if (orderController == null)
            return false;

        CustomerFoodResult result =
            orderController.TryReceiveFood(
                servedFood,
                out ItemDefinition completedItem
            );

        switch (result)
        {
            case CustomerFoodResult.Partial:
                // Sipariþ devam ediyor.
                // Müþteri henüz yemek yemeye baþlamaz.
                return true;

            case CustomerFoodResult.Correct:
                StartCoroutine(EatingRoutine(completedItem));
                return true;

            case CustomerFoodResult.Wrong:
                StartCoroutine(WrongOrderRoutine());
                return false;

            case CustomerFoodResult.None:
            default:
                return false;
        }
    }




    private IEnumerator EatingRoutine(ItemDefinition orderedItem)
    {
        currentState = CustomerState.Eating;

        Order completedOrder =
            orderController != null
                ? orderController.CompletedOrder
                : null;

        if (diningController != null && completedOrder != null)
        {
            yield return diningController.DiningRoutine(
                completedOrder
            );

            ReportResult(CustomerResult.Served);
        }

        StartCoroutine(StandUpRoutine());
    }


    private IEnumerator WrongOrderRoutine()
    {
        if (currentState !=
            CustomerState.WaitingForFood)
        {
            yield break;
        }

        currentState =
            CustomerState.ReactingToWrongOrder;

        if (animationController != null)
        {
            animationController
                .PlayWrongOrderReaction();
        }

        yield return new WaitForSeconds(
            wrongOrderReactionDuration
        );

        ReportResult(CustomerResult.WrongOrder);

        StartCoroutine(
            StandUpRoutine()
        );
    }

}