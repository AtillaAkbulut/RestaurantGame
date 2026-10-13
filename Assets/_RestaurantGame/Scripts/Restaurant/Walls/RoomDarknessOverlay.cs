
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class RoomDarknessOverlay : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private float fadeDuration = 0.35f;

    private Renderer overlayRenderer;
    private Material materialInstance;

    private float currentAlpha = 1f;
    private float targetAlpha = 1f;

    private static readonly int BaseColorID =
        Shader.PropertyToID("_BaseColor");

    private void Awake()
    {
        overlayRenderer = GetComponent<Renderer>();

        materialInstance = new Material(
            overlayRenderer.sharedMaterial
        );

        overlayRenderer.sharedMaterial = materialInstance;

        SetAlphaImmediate(1f);
    }

    private void Update()
    {
        if (Mathf.Approximately(currentAlpha, targetAlpha))
            return;

        float speed = fadeDuration <= 0.001f
            ? 1000f
            : 1f / fadeDuration;

        currentAlpha = Mathf.MoveTowards(
            currentAlpha,
            targetAlpha,
            speed * Time.deltaTime
        );

        ApplyAlpha(currentAlpha);
    }

    public void SetDarkness(bool dark)
    {
        targetAlpha = dark ? 1f : 0f;

        // Kararma baþlýyorsa renderer açýk olmalý.
        if (dark)
            overlayRenderer.enabled = true;
    }

    public void SetDarknessImmediate(bool dark)
    {
        SetAlphaImmediate(dark ? 1f : 0f);
    }

    private void SetAlphaImmediate(float alpha)
    {
        currentAlpha = alpha;
        targetAlpha = alpha;

        ApplyAlpha(alpha);
    }

    private void ApplyAlpha(float alpha)
    {
        if (materialInstance == null)
            return;

        if (!materialInstance.HasProperty(BaseColorID))
        {
            Debug.LogError(
                $"RoomDarknessOverlay: {materialInstance.name} " +
                "material'ýnda _BaseColor bulunamadý.",
                this
            );
            return;
        }

        Color color = materialInstance.GetColor(BaseColorID);
        color.a = alpha;

        materialInstance.SetColor(BaseColorID, color);

        // Tamamen görünmez olduðunda renderer'ý kapat.
        overlayRenderer.enabled = alpha > 0.001f;
    }

    private void OnDestroy()
    {
        if (materialInstance != null)
            Destroy(materialInstance);
    }
}
