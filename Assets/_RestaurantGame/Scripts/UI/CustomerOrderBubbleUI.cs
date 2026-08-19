using UnityEngine;
using UnityEngine.UI;

public class CustomerOrderBubbleUI : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private Image foodIcon;

    private void Awake()
    {
        Hide();
    }

    public void Show(Sprite icon)
    {
        if (root == null)
            return;

        if (foodIcon != null)
            foodIcon.sprite = icon;

        root.SetActive(true);
    }

    public void Hide()
    {
        if (root != null)
            root.SetActive(false);
    }
}