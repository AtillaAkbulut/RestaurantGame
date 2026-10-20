
using UnityEngine;

public class VegetableVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private VegetableItem vegetableItem;

    [Header("Models")]
    [SerializeField] private GameObject wholeModel;
    [SerializeField] private GameObject choppedModel;

    private void OnEnable()
    {
        if (vegetableItem != null)
            vegetableItem.StateChanged += UpdateVisual;

        if (vegetableItem != null)
            UpdateVisual(vegetableItem.CurrentState);
    }

    private void OnDisable()
    {
        if (vegetableItem != null)
            vegetableItem.StateChanged -= UpdateVisual;
    }

    private void UpdateVisual(VegetableState state)
    {
        if (wholeModel != null)
            wholeModel.SetActive(state == VegetableState.Whole);

        if (choppedModel != null)
            choppedModel.SetActive(state == VegetableState.Chopped);
    }
}
