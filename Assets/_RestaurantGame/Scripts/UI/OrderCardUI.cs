using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderCardUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image foodIcon;
    [SerializeField] private TMP_Text foodNameText;
    [SerializeField] private TMP_Text remainingTimeText;

    private Order order;

    public Order Order => order;

    public void Setup(Order newOrder)
    {
        order = newOrder;

        if (order == null)
            return;

        if (foodIcon != null)
            foodIcon.sprite = order.RequestedItem.Icon;

        if (foodNameText != null)
            foodNameText.text = order.RequestedItem.ItemName;

        UpdateTime();
    }

    private void Update()
    {
        if (order == null)
            return;

        UpdateTime();
    }

    private void UpdateTime()
    {
        float remaining =
            Mathf.Max(0f, order.RemainingTime);

        int minutes =
            Mathf.FloorToInt(remaining / 60f);

        int seconds =
            Mathf.FloorToInt(remaining % 60f);

        if (remainingTimeText != null)
        {
            remainingTimeText.text =
                $"{minutes:00}:{seconds:00}";
        }
    }
}