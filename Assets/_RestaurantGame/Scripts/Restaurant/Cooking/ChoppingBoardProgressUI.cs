
using UnityEngine;
using UnityEngine.UI;

public class ChoppingBoardProgressUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HoldInteraction holdInteraction;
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
        if (holdInteraction == null ||
            uiRoot == null ||
            slider == null)
            return;

        bool show = holdInteraction.IsHolding;

        if (uiRoot.activeSelf != show)
            uiRoot.SetActive(show);

        if (!show)
        {
            slider.value = 0f;
            return;
        }

        slider.value = holdInteraction.NormalizedProgress;
    }
}
