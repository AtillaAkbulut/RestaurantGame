using System;
using System.Collections;
using UnityEngine;

public class PoliceInspectionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private EncounterManager encounterManager;

    [SerializeField]
    private PoliceController policePrefab;

    [Header("Police Points")]
    [SerializeField]
    private Transform spawnPoint;

    [SerializeField]
    private Transform entrancePoint;

    [SerializeField]
    private Transform exitPoint;

    [SerializeField]
    private Transform[] inspectionPoints;

    [Header("Timing")]
    [SerializeField]
    private float inspectionDelay = 30f;


    [Header("Failure")]
    [SerializeField]
    private HealthComponent playerHealth;

    private PoliceController activePolice;
    private Coroutine inspectionRoutine;

    public event Action InspectionPassed;
    public event Action InspectionFailed;

    public bool InspectionPending =>
        inspectionRoutine != null;

    public bool InspectionActive =>
        activePolice != null;

    private void Awake()
    {
        if (encounterManager == null)
        {
            encounterManager =
                FindFirstObjectByType<EncounterManager>();
        }

        if (playerHealth == null)
        {
            PlayerController player =
                FindFirstObjectByType<PlayerController>();

            if (player != null)
            {
                playerHealth =
                    player.GetComponent<HealthComponent>();
            }
        }
    }

    private void OnEnable()
    {
        if (encounterManager != null)
        {
            encounterManager.EncounterCompleted +=
                HandleEncounterCompleted;
        }
    }

    private void OnDisable()
    {
        if (encounterManager != null)
        {
            encounterManager.EncounterCompleted -=
                HandleEncounterCompleted;
        }
    }

    private void HandleEncounterCompleted()
    {
        if (inspectionRoutine != null)
            return;

        if (activePolice != null)
            return;

        inspectionRoutine =
            StartCoroutine(
                InspectionDelayRoutine()
            );
    }

    private IEnumerator InspectionDelayRoutine()
    {
        yield return new WaitForSeconds(
            inspectionDelay
        );

        inspectionRoutine = null;

        SpawnPolice();
    }

    private void SpawnPolice()
    {
        if (policePrefab == null)
            return;

        if (spawnPoint == null)
            return;

        activePolice =
            Instantiate(
                policePrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

        activePolice.Initialize(
            entrancePoint,
            inspectionPoints,
            exitPoint,
            HandleInspectionPassed,
            HandleEvidenceFound
        );
    }

    private void HandleInspectionPassed()
    {
        Debug.Log("Police inspection passed.");

        activePolice = null;

        InspectionPassed?.Invoke();
    }

    private void HandleEvidenceFound()
    {
        Debug.Log(
            "Police found evidence. Inspection failed."
        );

        InspectionFailed?.Invoke();

        if (playerHealth != null &&
            !playerHealth.IsDead)
        {
            playerHealth.Kill();
        }
    }
}