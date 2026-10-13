
using System.Collections.Generic;
using UnityEngine;

public class CameraObstacleFader : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Camera mainCamera;

    [Header("Detection")]
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float sphereRadius = 0.35f;

    private readonly HashSet<CameraFadeTarget> previousTargets =
        new HashSet<CameraFadeTarget>();

    private readonly HashSet<CameraFadeTarget> currentTargets =
        new HashSet<CameraFadeTarget>();

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (player == null || mainCamera == null)
            return;

        currentTargets.Clear();

        Vector3 start = mainCamera.transform.position;
        Vector3 end = player.position + Vector3.up;

        Vector3 direction = end - start;
        float distance = direction.magnitude;

        if (distance < 0.001f)
            return;

        RaycastHit[] hits = Physics.SphereCastAll(
            start,
            sphereRadius,
            direction.normalized,
            distance,
            obstacleMask,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit hit in hits)
        {
            CameraFadeTarget target =
                hit.collider.GetComponentInParent<CameraFadeTarget>();

            if (target == null)
                continue;

            currentTargets.Add(target);
            target.SetFade(true);
        }

        foreach (CameraFadeTarget target in previousTargets)
        {
            if (target != null && !currentTargets.Contains(target))
                target.SetFade(false);
        }

        previousTargets.Clear();

        foreach (CameraFadeTarget target in currentTargets)
            previousTargets.Add(target);
    }
}
