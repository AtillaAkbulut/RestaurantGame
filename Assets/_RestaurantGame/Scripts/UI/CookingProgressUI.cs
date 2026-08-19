using UnityEngine;
using UnityEngine.UI;

public class CookingProgressUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CookableItem cookableItem;
    [SerializeField] private GameObject uiRoot;
    [SerializeField] private Slider slider;

    private void Awake()
    {
        if (uiRoot != null)
            uiRoot.SetActive(false);

        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0f;
        }
    }

    private void Update()
    {
        if (cookableItem == null ||
            uiRoot == null ||
            slider == null)
            return;

        bool show = cookableItem.IsHeating;

        if (uiRoot.activeSelf != show)
            uiRoot.SetActive(show);

        if (!show)
            return;

        slider.value = cookableItem.NormalizedProgress;
    }
}