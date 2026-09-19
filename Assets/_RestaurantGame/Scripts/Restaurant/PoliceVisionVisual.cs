using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class PoliceVisionVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private PoliceVisionController vision;

    [Header("Visual")]
    [SerializeField]
    [Range(3, 64)]
    private int segments = 24;

    [SerializeField]
    private float groundOffset = 0.03f;

    private Mesh visionMesh;

    private void Awake()
    {
        if (vision == null)
        {
            vision =
                GetComponentInParent<
                    PoliceVisionController>();
        }

        CreateMesh();
    }

    private void LateUpdate()
    {
        UpdateMesh();
    }

    private void CreateMesh()
    {
        visionMesh = new Mesh();
        visionMesh.name = "Police Vision Cone";

        MeshFilter meshFilter =
            GetComponent<MeshFilter>();

        meshFilter.sharedMesh =
            visionMesh;
    }

    private void UpdateMesh()
    {
        if (vision == null ||
            visionMesh == null)
        {
            return;
        }

        int vertexCount =
            segments + 2;

        Vector3[] vertices =
            new Vector3[vertexCount];

        int[] triangles =
            new int[segments * 3];

        // Cone baþlangýcý.
        vertices[0] =
            Vector3.up * groundOffset;

        float halfAngle =
            vision.ViewAngle * 0.5f;

        for (int i = 0; i <= segments; i++)
        {
            float t =
                (float)i / segments;

            float angle =
                Mathf.Lerp(
                    -halfAngle,
                    halfAngle,
                    t
                );

            Vector3 direction =
                Quaternion.Euler(
                    0f,
                    angle,
                    0f
                ) * Vector3.forward;

            vertices[i + 1] =
                direction *
                vision.ViewDistance;

            vertices[i + 1].y =
                groundOffset;
        }

        for (int i = 0; i < segments; i++)
        {
            int triangleIndex =
                i * 3;

            triangles[triangleIndex] =
                0;

            triangles[triangleIndex + 1] =
                i + 1;

            triangles[triangleIndex + 2] =
                i + 2;
        }

        visionMesh.Clear();

        visionMesh.vertices =
            vertices;

        visionMesh.triangles =
            triangles;

        visionMesh.RecalculateNormals();
        visionMesh.RecalculateBounds();
    }
}