using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAimController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;

    [Header("Ground")]
    [SerializeField] private LayerMask aimGroundMask;

    private Vector3 aimDirection;

    public Vector3 AimDirection => aimDirection;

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
        if (mainCamera == null)
            return;

        if (Mouse.current == null)
            return;

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray =
            mainCamera.ScreenPointToRay(mousePosition);

        if (!Physics.Raycast(
                ray,
                out RaycastHit hit,
                100f,
                aimGroundMask))
        {
            return;
        }

        Vector3 direction =
            hit.point - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        aimDirection = direction.normalized;
    }
}