using UnityEngine;

public class DishVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DishState dishState;
    [SerializeField] private Renderer targetRenderer;

    [Header("Materials")]
    [SerializeField] private Material cleanMaterial;
    [SerializeField] private Material dirtyMaterial;

    private void OnEnable()
    {
        if (dishState == null)
            return;

        dishState.CleanlinessChanged += OnCleanlinessChanged;
        UpdateVisual(dishState.Cleanliness);
    }

    private void OnDisable()
    {
        if (dishState == null)
            return;

        dishState.CleanlinessChanged -= OnCleanlinessChanged;
    }

    private void OnCleanlinessChanged(DishCleanliness cleanliness)
    {
        UpdateVisual(cleanliness);
    }

    private void UpdateVisual(DishCleanliness cleanliness)
    {
        if (targetRenderer == null)
            return;

        targetRenderer.sharedMaterial =
            cleanliness == DishCleanliness.Clean
            ? cleanMaterial
            : dirtyMaterial;
    }
}