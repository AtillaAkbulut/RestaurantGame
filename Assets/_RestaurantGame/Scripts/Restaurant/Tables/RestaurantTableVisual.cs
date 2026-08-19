using UnityEngine;

public class RestaurantTableVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RestaurantTable table;
    [SerializeField] private Renderer targetRenderer;

    [Header("Materials")]
    [SerializeField] private Material cleanMaterial;
    [SerializeField] private Material dirtyMaterial;

    private bool lastDirtyState;

    private void Start()
    {
        if (table == null)
            return;

        lastDirtyState = table.IsDirty;
        UpdateVisual();
    }

    private void Update()
    {
        if (table == null)
            return;

        if (table.IsDirty == lastDirtyState)
            return;

        lastDirtyState = table.IsDirty;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (targetRenderer == null)
            return;

        targetRenderer.sharedMaterial =
            table.IsDirty
            ? dirtyMaterial
            : cleanMaterial;
    }
}