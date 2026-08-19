using UnityEngine;

public class CookableItemVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CookableItem cookableItem;
    [SerializeField] private Renderer itemRenderer;

    [Header("Materials")]
    [SerializeField] private Material rawMaterial;
    [SerializeField] private Material cookedMaterial;
    [SerializeField] private Material burntMaterial;

    private void OnEnable()
    {
        cookableItem.CookingStateChanged += OnCookingStateChanged;
        UpdateVisual(cookableItem.CurrentState);
    }

    private void OnDisable()
    {
        cookableItem.CookingStateChanged -= OnCookingStateChanged;
    }

    private void OnCookingStateChanged(CookingState state)
    {
        UpdateVisual(state);
    }

    private void UpdateVisual(CookingState state)
    {
        switch (state)
        {
            case CookingState.Raw:
                itemRenderer.material = rawMaterial;
                break;

            case CookingState.Cooked:
                itemRenderer.material = cookedMaterial;
                break;

            case CookingState.Burnt:
                itemRenderer.material = burntMaterial;
                break;
        }
    }
}