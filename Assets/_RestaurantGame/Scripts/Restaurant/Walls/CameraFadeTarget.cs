
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class CameraFadeTarget : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField, Range(0f, 1f)]
    private float fadedAlpha = 0.15f;

    [Header("Material Selection")]
    [SerializeField] private int fadeMaterialIndex = 0;

    [SerializeField]
    private float fadeDuration = 0.2f;

    private Renderer targetRenderer;
    private Material[] originalMaterials;
    private Material[] transparentMaterials;

    private float currentAlpha = 1f;
    private float targetAlpha = 1f;

    private static readonly int BaseColorID =
        Shader.PropertyToID("_BaseColor");

    private void Awake()
    {
        targetRenderer = GetComponent<Renderer>();

        originalMaterials = targetRenderer.sharedMaterials;
        transparentMaterials = new Material[originalMaterials.Length];
        for (int i = 0; i < originalMaterials.Length; i++)
        {
            Material source = originalMaterials[i];

            if (source == null)
                continue;

            if (i != fadeMaterialIndex)
            {
                transparentMaterials[i] = source;
                continue;
            }

            Material copy = new Material(source);

            copy.SetFloat("_Surface", 1f);
            copy.SetFloat("_Blend", 0f);

            copy.SetFloat(
                "_SrcBlend",
                (float)UnityEngine.Rendering.BlendMode.SrcAlpha
            );

            copy.SetFloat(
                "_DstBlend",
                (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha
            );

            copy.SetFloat("_ZWrite", 0f);

            copy.renderQueue =
                (int)UnityEngine.Rendering.RenderQueue.Transparent;

            copy.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            copy.DisableKeyword("_ALPHAPREMULTIPLY_ON");

            transparentMaterials[i] = copy;
        }

        // Her zaman transparent kopyalarý kullan.
        targetRenderer.materials = transparentMaterials;
    }

    private void Update()
    {
        float speed = fadeDuration <= 0.001f
            ? 1000f
            : 1f / fadeDuration;

        currentAlpha = Mathf.MoveTowards(
            currentAlpha,
            targetAlpha,
            speed * Time.deltaTime
        );

        // Sadece seçilen material slotunu kontrol et.
        if (transparentMaterials == null ||
            fadeMaterialIndex < 0 ||
            fadeMaterialIndex >= transparentMaterials.Length)
            return;

        Material material = transparentMaterials[fadeMaterialIndex];
        Material original = originalMaterials[fadeMaterialIndex];

        if (material == null || original == null)
            return;

        if (!material.HasProperty(BaseColorID) ||
            !original.HasProperty(BaseColorID))
            return;

        Color color = material.GetColor(BaseColorID);
        Color originalColor = original.GetColor(BaseColorID);

        color.a = originalColor.a * currentAlpha;

        material.SetColor(BaseColorID, color);
    }

    public void SetFade(bool fade)
    {
        targetAlpha = fade ? fadedAlpha : 1f;
    }

    private void OnDestroy()
    {
        if (transparentMaterials == null ||
            fadeMaterialIndex < 0 ||
            fadeMaterialIndex >= transparentMaterials.Length)
            return;

        Material material = transparentMaterials[fadeMaterialIndex];

        if (material != null &&
            material != originalMaterials[fadeMaterialIndex])
        {
            Destroy(material);
        }
    }
}
