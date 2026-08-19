using TMPro;
using UnityEngine;

public class PlateAreaVisual : MonoBehaviour
{
    [SerializeField] private PlateArea plateArea;
    [SerializeField] private GameObject cleanPlateVisual;
    [SerializeField] private TMP_Text countText;

    private int lastCount = -1;

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        if (plateArea == null)
            return;

        if (plateArea.CleanPlateCount != lastCount)
            Refresh();
    }

    private void Refresh()
    {
        if (plateArea == null)
            return;

        lastCount = plateArea.CleanPlateCount;

        if (cleanPlateVisual != null)
            cleanPlateVisual.SetActive(lastCount > 0);

        if (countText != null)
        {
            countText.gameObject.SetActive(lastCount > 0);
            countText.text = $"x{lastCount}";
        }
    }
}