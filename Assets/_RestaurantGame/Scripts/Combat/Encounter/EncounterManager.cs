using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class EncounterManager : MonoBehaviour
{
    public event Action EncounterCompleted;

    [Header("Enemy")]
    [SerializeField] private EnemyController enemyPrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] frontSpawnPoints;
    [SerializeField] private Transform[] backSpawnPoints;

    [Header("Test Encounter")]
    [SerializeField] private int frontEnemyCount = 2;
    [SerializeField] private int backEnemyCount = 1;
    [SerializeField] private float spawnInterval = 0.5f;

    [Header("Restaurant")]
    [SerializeField] private CustomerManager customerManager;

    [SerializeField] private CustomerSpawner customerSpawner;

    [Header("Group AI")]
    [SerializeField]
    private EnemyGroupCoordinator groupCoordinator;

    private readonly List<EnemyController> activeEnemies = new();

    private bool isSpawning;

    private bool encounterActive;

    public bool EncounterActive => encounterActive;
    public int ActiveEnemyCount => activeEnemies.Count;

    [ContextMenu("Start Test Encounter")]
    public void StartTestEncounter()
    {
        if (encounterActive)
            return;

        StartEncounter(
            frontEnemyCount,
            backEnemyCount
        );
    }

    public void StartEncounter(
    int frontCount,
    int backCount)
    {
        if (encounterActive)
            return;

        if (enemyPrefab == null)
            return;

        if (customerSpawner != null)
        {
            customerSpawner.SetSpawningEnabled(false);
        }

        if (customerManager != null)
        {
            customerManager.FleeAllCustomers();
        }

        encounterActive = true;

        StartCoroutine(
            SpawnEncounterRoutine(
                frontCount,
                backCount
            )
        );
    }

    private void SpawnEnemyFromGroup(
    Transform[] spawnGroup,
    int index)
    {
        if (spawnGroup == null ||
            spawnGroup.Length == 0)
        {
            return;
        }

        Transform spawnPoint =
            spawnGroup[
                index % spawnGroup.Length
            ];

        if (spawnPoint == null)
            return;

        EnemyController enemy =
            Instantiate(
                enemyPrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

        RegisterEnemy(enemy);
    }

    private void RegisterEnemy(EnemyController enemy)
    {
        if (enemy == null)
            return;

        activeEnemies.Add(enemy);

        if (groupCoordinator != null)
        {
            groupCoordinator.RegisterEnemy(enemy);
        }

        HealthComponent health =
            enemy.GetComponent<HealthComponent>();

        if (health != null)
        {
            health.Died +=
                () => OnEnemyDied(enemy);
        }
    }

    private void OnEnemyDied(EnemyController enemy)
    {
        if (enemy == null)
            return;

        activeEnemies.Remove(enemy);

        if (groupCoordinator != null)
        {
            groupCoordinator.UnregisterEnemy(enemy);
        }


        if (!isSpawning &&
            activeEnemies.Count <= 0)
        {
            CompleteEncounter();
        }
    }

    private void CompleteEncounter()
    {
        encounterActive = false;

        if (customerSpawner != null)
        {
            customerSpawner.SetSpawningEnabled(true);
        }

        EncounterCompleted?.Invoke();

        Debug.Log("Encounter Complete");
    }

    private IEnumerator SpawnEncounterRoutine(
    int frontCount,
    int backCount)
    {
        isSpawning = true;

        for (int i = 0; i < frontCount; i++)
        {
            SpawnEnemyFromGroup(
                frontSpawnPoints,
                i
            );

            if (spawnInterval > 0f)
                yield return new WaitForSeconds(spawnInterval);
        }

        for (int i = 0; i < backCount; i++)
        {
            SpawnEnemyFromGroup(
                backSpawnPoints,
                i
            );

            if (spawnInterval > 0f)
                yield return new WaitForSeconds(spawnInterval);
        }

        isSpawning = false;
        // Hiç enemy spawn edilemediyse encounter açýk kalmasýn.
        if (activeEnemies.Count == 0)
        {
            CompleteEncounter();
        }
    }
}