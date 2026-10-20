
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderCardUI : MonoBehaviour
{
    [Header("Food 1")]
    [SerializeField] private Image foodIcon1;
    [SerializeField] private TMP_Text foodName1;
    [SerializeField] private GameObject checkmark1;

    [Header("Food 2")]
    [SerializeField] private GameObject foodSlot2;
    [SerializeField] private Image foodIcon2;
    [SerializeField] private TMP_Text foodName2;
    [SerializeField] private GameObject checkmark2;

    [Header("Progress")]
    [SerializeField] private Slider progressSlider;
    [SerializeField] private TMP_Text progressText;

    [Header("Timer")]
    [SerializeField] private TMP_Text remainingTimeText;

    [Header("Visual Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float deliveredAlpha = 0.4f;

    private Order order;

    public Order Order => order;

    public void Setup(Order newOrder)
    {
        order = newOrder;
        Refresh();
    }

    private void Update()
    {
        if (order == null)
            return;

        Refresh();
    }

    private void Refresh()
    {
        if (order == null)
            return;

        UpdateFoodSlot(
            order.Items[0],
            foodIcon1,
            foodName1,
            checkmark1
        );

        bool hasSecondFood = order.TotalCount > 1;

        if (foodSlot2 != null)
            foodSlot2.SetActive(hasSecondFood);

        if (hasSecondFood)
        {
            UpdateFoodSlot(
                order.Items[1],
                foodIcon2,
                foodName2,
                checkmark2
            );
        }

        if (progressSlider != null)
        {
            progressSlider.minValue = 0f;
            progressSlider.maxValue = 1f;
            progressSlider.value =
                (float)order.DeliveredCount / order.TotalCount;
        }

        if (progressText != null)
        {
            progressText.text =
                $"{order.DeliveredCount}/{order.TotalCount}";
        }

        float remaining = Mathf.Max(0f, order.RemainingTime);

        int minutes = Mathf.FloorToInt(remaining / 60f);
        int seconds = Mathf.FloorToInt(remaining % 60f);

        if (remainingTimeText != null)
        {
            remainingTimeText.text =
                $"{minutes:00}:{seconds:00}";
        }
    }

    private void UpdateFoodSlot(
        OrderItem item,
        Image icon,
        TMP_Text nameText,
        GameObject checkmark)
    {
        if (icon != null)
        {
            icon.sprite = item.Definition.Icon;

            Color color = icon.color;
            color.a = item.IsDelivered ? deliveredAlpha : 1f;
            icon.color = color;
        }

        if (nameText != null)
        {
            nameText.text = item.Definition.ItemName;

            Color color = nameText.color;
            color.a = item.IsDelivered ? deliveredAlpha : 1f;
            nameText.color = color;
        }

        if (checkmark != null)
            checkmark.SetActive(item.IsDelivered);
    }
}
