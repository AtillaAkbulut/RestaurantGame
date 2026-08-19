using System.Collections.Generic;
using UnityEngine;

public class OrderDrawerUI : MonoBehaviour
{
    [Header("Drawer")]
    [SerializeField] private RectTransform drawer;
    [SerializeField] private float openX = 0f;
    [SerializeField] private float closedX = -250f;
    [SerializeField] private float slideSpeed = 10f;

    [Header("Order List")]
    [SerializeField] private Transform orderListRoot;
    [SerializeField] private OrderCardUI orderCardPrefab;

    private readonly Dictionary<Order, OrderCardUI> cards = new();

    private bool isOpen;
    private Vector2 targetPosition;

    private void Awake()
    {
        SetDrawerTarget(false);
    }

    private void Update()
    {
        drawer.anchoredPosition = Vector2.Lerp(
            drawer.anchoredPosition,
            targetPosition,
            slideSpeed * Time.deltaTime
        );
    }

    public void Toggle()
    {
        isOpen = !isOpen;
        SetDrawerTarget(isOpen);
    }

    public void AddOrder(Order order)
    {
        if (order == null)
            return;

        if (cards.ContainsKey(order))
            return;

        OrderCardUI card =
            Instantiate(orderCardPrefab, orderListRoot);

        card.Setup(order);

        cards.Add(order, card);
    }

    public void RemoveOrder(Order order)
    {
        if (order == null)
            return;

        if (!cards.TryGetValue(order, out OrderCardUI card))
            return;

        cards.Remove(order);

        if (card != null)
            Destroy(card.gameObject);
    }

    private void SetDrawerTarget(bool open)
    {
        targetPosition = drawer.anchoredPosition;
        targetPosition.x = open ? openX : closedX;
    }
}