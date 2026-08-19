using TMPro;
using UnityEngine;

public class DishwashingStationVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DishwashingStation station;

    [Header("Dirty Side")]
    [SerializeField] private GameObject dirtyPlateVisual;
    [SerializeField] private TMP_Text dirtyCountText;

    private int lastDirtyCount = -1;

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        if (station == null)
            return;

        if (station.DirtyPlateCount != lastDirtyCount)
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        if (station == null)
            return;

        lastDirtyCount = station.DirtyPlateCount;

        if (dirtyPlateVisual != null)
        {
            dirtyPlateVisual.SetActive(lastDirtyCount > 0);
        }

        if (dirtyCountText != null)
        {
            bool shouldShow = lastDirtyCount > 0;

            dirtyCountText.gameObject.SetActive(shouldShow);

            if (shouldShow)
            {
                dirtyCountText.text = $"x{lastDirtyCount}";
            }
        }
    }
}