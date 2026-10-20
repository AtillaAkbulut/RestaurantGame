
using UnityEngine;

public class EggVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CookableItem cookableItem;

    [Header("Models")]
    [SerializeField] private GameObject wholeEggModel;
    [SerializeField] private GameObject crackedEggModel;
    [SerializeField] private Renderer crackedEggRenderer;

    [Header("Materials - Raw")]
    [SerializeField] private Material rawWhiteMaterial;
    [SerializeField] private Material rawYolkMaterial;

    [Header("Materials - Cooked")]
    [SerializeField] private Material cookedWhiteMaterial;
    [SerializeField] private Material cookedYolkMaterial;

    [Header("Materials - Burnt")]
    [SerializeField] private Material burntWhiteMaterial;
    [SerializeField] private Material burntYolkMaterial;

    private bool isCracked;

    private void OnEnable()
    {
        if (cookableItem != null)
        {
            cookableItem.CookingStateChanged += OnCookingStateChanged;
            UpdateMaterial(cookableItem.CurrentState);
        }

        UpdateModels();
    }

    private void OnDisable()
    {
        if (cookableItem != null)
            cookableItem.CookingStateChanged -= OnCookingStateChanged;
    }

    public void CrackEgg()
    {
        if (isCracked)
            return;

        isCracked = true;
        UpdateModels();

        if (cookableItem != null)
            UpdateMaterial(cookableItem.CurrentState);
    }

    private void UpdateModels()
    {
        if (wholeEggModel != null)
            wholeEggModel.SetActive(!isCracked);

        if (crackedEggModel != null)
            crackedEggModel.SetActive(isCracked);
    }

    private void OnCookingStateChanged(CookingState state)
    {
        UpdateMaterial(state);
    }

    private void UpdateMaterial(CookingState state)
    {
        if (crackedEggRenderer == null)
            return;

        Material whiteMaterial = null;
        Material yolkMaterial = null;

        switch (state)
        {
            case CookingState.Raw:
                whiteMaterial = rawWhiteMaterial;
                yolkMaterial = rawYolkMaterial;
                break;

            case CookingState.Cooked:
                whiteMaterial = cookedWhiteMaterial;
                yolkMaterial = cookedYolkMaterial;
                break;

            case CookingState.Burnt:
                whiteMaterial = burntWhiteMaterial;
                yolkMaterial = burntYolkMaterial;
                break;
        }

        crackedEggRenderer.sharedMaterials = new Material[]
        {
        whiteMaterial,
        yolkMaterial
        };
    }
}
