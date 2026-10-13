
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAimController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;

    [Header("Aim")]
    [SerializeField] private float aimPlaneHeight = 1f;

    private Vector3 aimDirection;
    private Vector3 aimPoint;
    private bool hasAimPoint;

    public Vector3 AimDirection => aimDirection;
    public Vector3 AimPoint => aimPoint;
    public bool HasAimPoint => hasAimPoint;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Update()
    {
        UpdateMouseAim();
    }

    private void UpdateMouseAim()
    {
        if (mainCamera == null || Mouse.current == null)
        {
            hasAimPoint = false;
            return;
        }

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray =
            mainCamera.ScreenPointToRay(mousePosition);

        // Fiziksel Ground collider'ýna ihtiyaç yok.
        Plane aimPlane = new Plane(
            Vector3.up,
            new Vector3(0f, aimPlaneHeight, 0f)
        );

        if (!aimPlane.Raycast(ray, out float distance))
        {
            hasAimPoint = false;
            return;
        }

        aimPoint = ray.GetPoint(distance);
        hasAimPoint = true;

        Vector3 direction =
            aimPoint - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
            aimDirection = direction.normalized;
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || !hasAimPoint)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(aimPoint, 0.12f);
    }
}
