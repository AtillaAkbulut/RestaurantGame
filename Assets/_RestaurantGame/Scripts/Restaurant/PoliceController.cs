using System;
using UnityEngine;

public class PoliceController : MonoBehaviour
{
    private enum PoliceState
    {
        Entering,
        Inspecting,
        Leaving,
        Finished
    }

    [Header("References")]
    [SerializeField]
    private PoliceNavigationController navigation;

    [Header("Vision")]
    [SerializeField]
    private PoliceVisionController vision;


    private bool evidenceFound;

    private Transform entrancePoint;
    private Transform[] inspectionPoints;
    private Transform exitPoint;

    private int currentInspectionIndex;

    private PoliceState currentState;

    private Action inspectionPassedCallback;
    private Action evidenceFoundCallback;

    private void Awake()
    {

        if (vision == null)
        {
            vision =
                GetComponent<PoliceVisionController>();
        }

        if (navigation == null)
        {
            navigation =
                GetComponent<
                    PoliceNavigationController>();
        }
    }

    public void Initialize(
        Transform entrance,
        Transform[] points,
        Transform exit,
        Action onInspectionPassed,
        Action onEvidenceFound)
    {
        entrancePoint = entrance;
        inspectionPoints = points;
        exitPoint = exit;

        inspectionPassedCallback =
            onInspectionPassed;

        evidenceFoundCallback =
            onEvidenceFound;

        currentInspectionIndex = 0;

        BeginEntering();
    }

    private void Update()
    {
        CheckForEvidence();

        if (evidenceFound)
            return;

        if (navigation == null)
            return;

        switch (currentState)
        {
            case PoliceState.Entering:
                UpdateEntering();
                break;

            case PoliceState.Inspecting:
                UpdateInspecting();
                break;

            case PoliceState.Leaving:
                UpdateLeaving();
                break;
        }
    }

    private void BeginEntering()
    {
        currentState =
            PoliceState.Entering;

        if (entrancePoint == null)
        {
            BeginInspection();
            return;
        }

        navigation.MoveTo(
            entrancePoint.position
        );
    }

    private void UpdateEntering()
    {
        if (!navigation.HasReachedDestination())
            return;

        BeginInspection();
    }

    private void BeginInspection()
    {
        currentState =
            PoliceState.Inspecting;

        currentInspectionIndex = 0;

        MoveToCurrentInspectionPoint();
    }

    private void CheckForEvidence()
    {
        if (evidenceFound)
            return;

        if (vision == null)
            return;

        if (currentState ==
            PoliceState.Finished)
        {
            return;
        }

        if (!vision.TryFindEvidence(
                out MonoBehaviour evidence))
        {
            return;
        }

        evidenceFound = true;

        navigation?.Stop();

        Debug.Log(
            $"POLICE FOUND EVIDENCE: " +
            $"{evidence.name}"
        );

        evidenceFoundCallback?.Invoke();
    }

    private void MoveToCurrentInspectionPoint()
    {
        if (inspectionPoints == null ||
            inspectionPoints.Length == 0)
        {
            BeginLeaving();
            return;
        }

        if (currentInspectionIndex >=
            inspectionPoints.Length)
        {
            BeginLeaving();
            return;
        }

        Transform point =
            inspectionPoints[
                currentInspectionIndex
            ];

        if (point == null)
        {
            currentInspectionIndex++;
            MoveToCurrentInspectionPoint();
            return;
        }

        navigation.MoveTo(
            point.position
        );
    }

    private void UpdateInspecting()
    {
        if (!navigation.HasReachedDestination())
            return;

        currentInspectionIndex++;

        MoveToCurrentInspectionPoint();
    }

    private void BeginLeaving()
    {
        currentState =
            PoliceState.Leaving;

        if (exitPoint == null)
        {
            FinishInspection();
            return;
        }

        navigation.MoveTo(
            exitPoint.position
        );
    }

    private void UpdateLeaving()
    {
        if (!navigation.HasReachedDestination())
            return;

        FinishInspection();
    }

    private void FinishInspection()
    {
        currentState =
            PoliceState.Finished;

        inspectionPassedCallback?.Invoke();

        Destroy(gameObject);
    }
}