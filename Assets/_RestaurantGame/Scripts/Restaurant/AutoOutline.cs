
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class AutoOutline : MonoBehaviour
{
    [Header("Outline")]
    [SerializeField] private Material outlineMaterial;

    private const string OutlineObjectName = "__AutoOutline";
    private GameObject outlineObject;

    private void Awake()
    {
        CreateOutline();
    }

    private void CreateOutline()
    {
        MeshFilter sourceFilter = GetComponent<MeshFilter>();
        MeshRenderer sourceRenderer = GetComponent<MeshRenderer>();

        if (outlineMaterial == null || sourceFilter.sharedMesh == null)
        {
            Debug.LogWarning($"AutoOutline: Missing material or mesh on {name}.", this);
            return;
        }

        // Prevent duplicate outline objects.
        Transform existing = transform.Find(OutlineObjectName);

        if (existing != null)
        {
            outlineObject = existing.gameObject;
            Destroy(outlineObject);
        }

        outlineObject = new GameObject(OutlineObjectName);
        outlineObject.transform.SetParent(transform, false);

        // Match the source mesh's local coordinates.
        outlineObject.transform.localPosition = Vector3.zero;
        outlineObject.transform.localRotation = Quaternion.identity;
        outlineObject.transform.localScale = Vector3.one;

        MeshFilter outlineFilter = outlineObject.AddComponent<MeshFilter>();
        outlineFilter.sharedMesh = sourceFilter.sharedMesh;

        MeshRenderer outlineRenderer = outlineObject.AddComponent<MeshRenderer>();

        // One outline material for each submesh.
        int subMeshCount = sourceFilter.sharedMesh.subMeshCount;
        Material[] outlineMaterials = new Material[subMeshCount];

        for (int i = 0; i < subMeshCount; i++)
        {
            outlineMaterials[i] = outlineMaterial;
        }

        outlineRenderer.sharedMaterials = outlineMaterials;

        // Match visibility behavior.
        outlineRenderer.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        outlineRenderer.receiveShadows = false;
        outlineRenderer.lightProbeUsage =
            UnityEngine.Rendering.LightProbeUsage.Off;

        outlineRenderer.reflectionProbeUsage =
            UnityEngine.Rendering.ReflectionProbeUsage.Off;

        outlineRenderer.enabled = sourceRenderer.enabled;
    }

    private void OnDestroy()
    {
        if (outlineObject != null)
        {
            Destroy(outlineObject);
        }
    }
}

