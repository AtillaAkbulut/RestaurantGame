using System.Collections;
using UnityEngine;
using UnityEngine.AI;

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
    Leaving
}

public class CustomerController : Interactable
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private CustomerAnimationController animationController;

    

    [Header("Settings")]
    [SerializeField] private float arrivalDistance = 0.15f;
    //[SerializeField] private float testSeatedDuration = 5f;
    [SerializeField] private float sitAnimationDuration = 1f;
    [SerializeField] private float standUpAnimationDuration = 1f;

    [Header("Movement")]
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Waiting")]
    [SerializeField] private float tableSearchInterval = 0.5f;

    [Header("Dirty Table")]
    [SerializeField] private float dirtyTablePatience = 30f;

    [Header("Order")]
    [SerializeField] private ItemDefinition requestedItem;

    [Header("Order UI")]
    [SerializeField] private CustomerOrderBubbleUI orderBubbleUI;

    [Header("Payment")]
    [SerializeField] private bool paysForFood = true;

    [Header("Eating")]
    [SerializeField] private float eatingDuration = 5f;

    [Header("Wrong Order")]
    [SerializeField] private float wrongOrderReactionDuration = 1.5f;

    private Wallet wallet;

    private OrderManager orderManager;
    private Order currentOrder;
    public Order CurrentOrder => currentOrder;
    public ItemDefinition RequestedItem => requestedItem;



    private float tableSearchTimer;

    private Vector3 sitStartPosition;
    private Quaternion sitStartRotation;

    private RestaurantTableRegistry tableRegistry;
    private RestaurantTable currentTable;
    private Transform exitPoint;

    private CustomerState currentState;

    public CustomerState CurrentState => currentState;

    public void Initialize(
        RestaurantTableRegistry registry,
        Transform restaurantExit,
        OrderManager restaurantOrderManager,
        Wallet restaurantWallet)
    {
        tableRegistry = registry;
        exitPoint = restaurantExit;
        orderManager = restaurantOrderManager;
        wallet = restaurantWallet;

        agent.updateRotation = false;

        FindTable();
    }

    private void Awake()
    {
        if (agent != null)
        {
            agent.updateRotation = false;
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
                RotateTowardsMovement();
                CheckTableArrival();
                break;

            case CustomerState.Leaving:
                RotateTowardsMovement();
                CheckExitArrival();
                break;
        }
    }



    private void FindTable()
    {
        currentState = CustomerState.FindingTable;

        RestaurantTable table =
            tableRegistry.FindBestAvailableTable(transform.position);

        if (table == null)
        {
            EnterWaitingForTable();
            return;
        }

        if (!table.TryReserve(this))
        {
            EnterWaitingForTable();
            return;
        }

        currentTable = table;

        WalkToTable();
    }

    private void EnterWaitingForTable()
    {
        currentState = CustomerState.WaitingForTable;
        tableSearchTimer = 0f;

        if (agent.enabled)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    private void UpdateWaitingForTable()
    {
        tableSearchTimer -= Time.deltaTime;

        if (tableSearchTimer > 0f)
            return;

        tableSearchTimer = tableSearchInterval;

        RestaurantTable table =
            tableRegistry.FindBestAvailableTable(transform.position);

        if (table == null)
            return;

        if (!table.TryReserve(this))
            return;

        currentTable = table;

        WalkToTable();
    }

    private void WalkToTable()
    {
        currentState = CustomerState.WalkingToTable;

        agent.isStopped = false;
        agent.SetDestination(
            currentTable.ApproachPoint.position
        );
    }

    private void CheckTableArrival()
    {
        if (agent.pathPending)
            return;

        if (agent.remainingDistance > arrivalDistance)
            return;

        if (agent.velocity.sqrMagnitude > 0.01f)
            return;

        StartCoroutine(SitRoutine());
    }

    private IEnumerator SitRoutine()
    {
        currentState = CustomerState.Sitting;

        agent.isStopped = true;
        agent.ResetPath();
        agent.enabled = false;

        sitStartPosition = transform.position;
        sitStartRotation = transform.rotation;

        Vector3 targetPosition = currentTable.SeatPoint.position;
        Quaternion targetRotation = currentTable.SeatPoint.rotation;

        currentTable.MarkOccupied(this);

        animationController.SetSeated(true);

        float elapsed = 0f;

        while (elapsed < sitAnimationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / sitAnimationDuration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(
                sitStartPosition,
                targetPosition,
                t
            );

            transform.rotation = Quaternion.Slerp(
                sitStartRotation,
                targetRotation,
                t
            );

            yield return null;
        }

        transform.position = targetPosition;
        transform.rotation = targetRotation;


        if (currentTable.IsDirty)
        {
            StartCoroutine(WaitForCleanTableRoutine());
        }
        else
        {
            currentState = CustomerState.WaitingForOrder;
        }

    }

    private IEnumerator WaitForCleanTableRoutine()
    {
        currentState = CustomerState.WaitingForCleanTable;

        float remainingTime = dirtyTablePatience;

        while (remainingTime > 0f)
        {
            if (currentTable == null)
                yield break;

            // Masa temizlendiyse normal sipariþ akýþýna geç.
            if (!currentTable.IsDirty)
            {
                currentState = CustomerState.WaitingForOrder;
                yield break;
            }

            remainingTime -= Time.deltaTime;

            yield return null;
        }

        // Süre bitti ve masa hâlâ kirli.
        StartCoroutine(DirtyTableTimeoutRoutine());
    }

    private IEnumerator DirtyTableTimeoutRoutine()
    {
        currentState =
            CustomerState.ReactingToWrongOrder;

        animationController.PlayWrongOrderReaction();

        yield return new WaitForSeconds(
            wrongOrderReactionDuration
        );

        StartCoroutine(StandUpRoutine());
    }

    public override void Interact(PlayerInteractor interactor)
    {
        if (currentState == CustomerState.WaitingForOrder)
        {
            TakeOrder();
            return;
        }
    }

    private IEnumerator HideOrderBubbleRoutine()
    {
        yield return new WaitForSeconds(1.5f);

        if (orderBubbleUI != null)
            orderBubbleUI.Hide();
    }

    private void TakeOrder()
    {
        if (orderManager == null)
            return;

        if (requestedItem == null)
            return;

        if (currentOrder != null)
            return;

        currentOrder = orderManager.CreateOrder(
            this,
            requestedItem
        );

        orderManager.MarkOrderTaken(currentOrder);

        currentState = CustomerState.WaitingForFood;

        if (orderBubbleUI != null)
            orderBubbleUI.Show(requestedItem.Icon);

        StartCoroutine(HideOrderBubbleRoutine());
    }
    private IEnumerator StandUpRoutine()
    {
        currentState = CustomerState.StandingUp;

        Vector3 startPosition = transform.position;
        Vector3 targetPosition = sitStartPosition;

        Quaternion startRotation = transform.rotation;

        // Oturmadan önceki yön + 90 derece saða.
        Quaternion targetRotation =
            sitStartRotation * Quaternion.Euler(0f, -90f, 0f);

        animationController.PlayStandUp();

        float elapsed = 0f;

        while (elapsed < standUpAnimationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / standUpAnimationDuration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            transform.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                t
            );

            yield return null;
        }

        transform.position = targetPosition;
        transform.rotation = targetRotation;

        currentTable.ReleaseCustomer();
        currentTable = null;

        agent.enabled = true;
        agent.isStopped = false;

        currentState = CustomerState.Leaving;

        agent.SetDestination(exitPoint.position);
    }

    private void CheckExitArrival()
    {
        if (agent.pathPending)
            return;

        if (agent.remainingDistance > arrivalDistance)
            return;

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        // Customer beklenmedik þekilde yok edilirse
        // reserved table kilitli kalmasýn.
        if (currentTable != null)
        {
            currentTable.ReleaseCustomer();
            currentTable = null;
        }
    }

    private void RotateTowardsMovement()
    {
        if (!agent.enabled)
            return;

        Vector3 velocity = agent.velocity;

        velocity.y = 0f;

        if (velocity.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(velocity.normalized);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public void OnOrderFailed()
    {
        if (currentState != CustomerState.WaitingForFood)
            return;

        currentOrder = null;

        StartCoroutine(StandUpRoutine());
    }

    public bool TryReceiveFood(ItemDefinition servedItem)
    {
        if (currentState != CustomerState.WaitingForFood)
            return false;

        if (currentOrder == null)
            return false;

        // Doðru yemek deðilse:
        // null dahil bütün yanlýþ teslimatlar buraya girer.
        if (servedItem != currentOrder.RequestedItem)
        {
            StartCoroutine(WrongOrderRoutine());
            return false;
        }

        CompleteCurrentOrder();
        return true;
    }

    private void CompleteCurrentOrder()
    {
        if (currentOrder == null)
            return;

        Order completedOrder = currentOrder;
        currentOrder = null;

        orderManager.CompleteOrder(completedOrder);

        StartCoroutine(
            EatingRoutine(completedOrder.RequestedItem)
        );
    }

    private IEnumerator EatingRoutine(ItemDefinition orderedItem)
    {
        currentState = CustomerState.Eating;

        animationController.SetEating(true);

        yield return new WaitForSeconds(eatingDuration);

        animationController.SetEating(false);

        FinishEating();

        ProcessPayment(orderedItem);

        StartCoroutine(StandUpRoutine());
    }

    private void FinishEating()
    {
        if (currentTable == null)
            return;

        ItemSlot servingSlot =
            currentTable.ServingSlot;

        if (servingSlot == null || !servingSlot.IsOccupied)
            return;

        Carryable plate =
            servingSlot.CurrentItem;

        if (plate == null)
            return;

        // Plate içindeki yemeði bul.
        ItemSlot foodSlot =
            plate.GetComponent<ItemSlot>();

        if (foodSlot != null && foodSlot.IsOccupied)
        {
            Carryable food =
                foodSlot.TakeItem();

            if (food != null)
                Destroy(food.gameObject);
        }

        // Plate'i dirty yap.
        DishState dishState =
            plate.GetComponent<DishState>();

        if (dishState != null)
            dishState.SetDirty();

        // Table'ý dirty yap.
        currentTable.SetDirty(true);
    }

    private IEnumerator WrongOrderRoutine()
    {
        if (currentState != CustomerState.WaitingForFood)
            yield break;

        currentState = CustomerState.ReactingToWrongOrder;

        if (currentOrder != null)
        {
            Order wrongOrder = currentOrder;
            currentOrder = null;

            orderManager.CancelOrder(wrongOrder);
        }

        animationController.PlayWrongOrderReaction();

        yield return new WaitForSeconds(
            wrongOrderReactionDuration
        );

        StartCoroutine(StandUpRoutine());
    }

    private void ProcessPayment(ItemDefinition orderedItem)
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