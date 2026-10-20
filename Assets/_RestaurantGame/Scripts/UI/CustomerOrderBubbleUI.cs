
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CustomerOrderBubbleUI : MonoBehaviour
{
    [SerializeField] private GameObject root;

    [Header("Food Icons")]
    [SerializeField] private Image foodIcon1;
    [SerializeField] private GameObject foodSlot2;
    [SerializeField] private Image foodIcon2;

    private void Awake()
    {
        Hide();
    }

    public void Show(IReadOnlyList<OrderItem> items)
    {
        if (root == null || items == null || items.Count == 0)
            return;

        if (foodIcon1 != null)
            foodIcon1.sprite = items[0].Definition.Icon;

        bool hasSecondFood = items.Count > 1;

        if (foodSlot2 != null)
            foodSlot2.SetActive(hasSecondFood);

        if (hasSecondFood && foodIcon2 != null)
            foodIcon2.sprite = items[1].Definition.Icon;

        root.SetActive(true);
    }

    public void Hide()
    {
        if (root != null)
            root.SetActive(false);
    }
}
