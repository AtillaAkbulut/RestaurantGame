
using System;
using System.Collections;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    public event Action<DayState> DayStateChanged;

    [Header("Configuration")]
    [SerializeField] private DayConfig dayConfig;

    [Header("References")]
    [SerializeField] private CustomerSpawner customerSpawner;
    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private EncounterManager encounterManager;

    [Header("Replacement Customers")]
    [SerializeField] private float replacementSpawnInterval = 15f;

    private int replacementCustomersSpawned;
    private int totalNormalCustomersSpawned;

    [Header("Runtime")]
    [SerializeField]
    private DayState currentState =
        DayState.Preparing;

    private float elapsedDayTime;
    private int currentEventIndex;
    private bool encounterCompleted;

    public DayState CurrentState => currentState;
    public DayConfig CurrentConfig => dayConfig;
    public float ElapsedDayTime => elapsedDayTime;

    private void Start()
    {
        StartDay();
    }

    private void Update()
    {
        if (currentState != DayState.Running)
            return;

        elapsedDayTime += Time.deltaTime;
    }

    public void StartDay()
    {
        if (dayConfig == null ||
            customerSpawner == null ||
            customerManager == null ||
            encounterManager == null)
        {
            Debug.LogError(
                "DayManager: Missing references.",
                this
            );
            return;
        }

        replacementCustomersSpawned = 0;
        totalNormalCustomersSpawned = 0;
        elapsedDayTime = 0f;
        currentEventIndex = 0;
        encounterCompleted = false;

        ChangeState(DayState.Running);

        Debug.Log(
            $"Day {dayConfig.dayNumber} started."
        );

        StartCoroutine(RunDayEvents());
    }

    private IEnumerator RunDayEvents()
    {
        while (currentEventIndex < dayConfig.events.Count &&
               currentState == DayState.Running)
        {
            DayEventConfig dayEvent =
                dayConfig.events[currentEventIndex];

            if (dayEvent == null)
            {
                Debug.LogError(
                    $"DayManager: Event {currentEventIndex} is null.",
                    this
                );
                FailDay();
                yield break;
            }

            switch (dayEvent.eventType)
            {
                case DayEventType.CustomerWave:
                    yield return RunCustomerWave(dayEvent);
                    break;

                case DayEventType.Encounter:
                    yield return RunEncounter(dayEvent);
                    break;
            }

            currentEventIndex++;
        }


        if (currentState == DayState.Running)
        {
            Debug.Log("All scheduled day events processed.");

            yield return RunReplacementCustomers();

            if (currentState != DayState.Running)
                yield break;

            Debug.Log("All customer opportunities resolved.");

            yield return WaitForRestaurantToEmpty();

            if (currentState != DayState.Running)
                yield break;

            BeginClosing();
            EvaluateDayResult();
        }

    }

    private IEnumerator RunCustomerWave(DayEventConfig wave)
    {
        Debug.Log(
            $"Customer wave started: {wave.customerCount} customers."
        );

        for (int i = 0; i < wave.customerCount; i++)
        {
            CustomerController customer = null;

            while (customer == null &&
                   currentState == DayState.Running)
            {
                customer = customerSpawner.TrySpawnCustomer();

                if (customer == null)
                    yield return null;
            }

            if (currentState != DayState.Running)
                yield break;

            totalNormalCustomersSpawned++;

            Debug.Log(
                $"Customer spawned: {i + 1}/{wave.customerCount}"
            );

            if (i < wave.customerCount - 1 &&
                wave.spawnInterval > 0f)
            {
                yield return new WaitForSeconds(
                    wave.spawnInterval
                );
            }
        }


        Debug.Log("Customer wave completed.");
    }

    private IEnumerator RunEncounter(DayEventConfig config)
    {
        if (config.frontEnemyCount +
            config.backEnemyCount <= 0)
        {
            Debug.LogError(
                "DayManager: Encounter has no enemies.",
                this
            );

            FailDay();
            yield break;
        }

        float minimumTime = config.minimumDayTime;

        float maximumTime = Mathf.Max(
            minimumTime,
            config.maximumDayTime
        );

        int requiredServes =
            config.requiredSuccessfulServes;

        Debug.Log(
            $"Encounter waiting | Min: {minimumTime}s | " +
            $"Max: {maximumTime}s | " +
            $"Required serves: {requiredServes}"
        );

        while (currentState == DayState.Running)
        {
            bool minimumTimeReached =
                elapsedDayTime >= minimumTime;

            bool serveRequirementReached =
                customerManager.ServedCount >= requiredServes;

            bool maximumTimeReached =
                elapsedDayTime >= maximumTime;

            if ((minimumTimeReached &&
                 serveRequirementReached) ||
                maximumTimeReached)
            {
                break;
            }

            yield return null;
        }

        if (currentState != DayState.Running)
            yield break;

        if (encounterManager.EncounterActive)
        {
            Debug.LogError(
                "DayManager: Another encounter is already active.",
                this
            );

            FailDay();
            yield break;
        }

        encounterCompleted = false;

        // Subscribe before starting, so even an encounter
        // that completes immediately cannot be missed.
        encounterManager.EncounterCompleted +=
            OnEncounterCompleted;

        Debug.Log(
            $"Encounter starting at {elapsedDayTime:F1}s | " +
            $"Served: {customerManager.ServedCount}"
        );

        encounterManager.StartEncounter(
            config.frontEnemyCount,
            config.backEnemyCount
        );

        if (!encounterManager.EncounterActive &&
            !encounterCompleted)
        {
            encounterManager.EncounterCompleted -=
                OnEncounterCompleted;

            Debug.LogError(
                "DayManager: Encounter failed to start.",
                this
            );

            FailDay();
            yield break;
        }

        while (!encounterCompleted &&
               currentState == DayState.Running)
        {
            yield return null;
        }

        encounterManager.EncounterCompleted -=
            OnEncounterCompleted;

        if (currentState != DayState.Running)
            yield break;

        Debug.Log(
            "Encounter finished. Continuing day events."
        );
    }


    private IEnumerator RunReplacementCustomers()
    {
        // Önce normal müþterilerin sonuçlanmasýný bekle.
        while (currentState == DayState.Running &&
               customerManager.PendingCustomerCount > 0)
        {
            yield return null;
        }

        if (currentState != DayState.Running)
            yield break;

        int requiredServes =
            dayConfig.requiredSuccessfulServes;

        int served =
            customerManager.ServedCount;

        int missingServes =
            Mathf.Max(0, requiredServes - served);

        int availableReplacements =
            Mathf.Min(
                customerManager.FledEncounterCount,
                dayConfig.maxReplacementCustomers
            );

        int replacementsToSpawn =
            Mathf.Min(missingServes, availableReplacements);

        Debug.Log(
            $"Replacement calculation | " +
            $"Missing: {missingServes} | " +
            $"Available: {availableReplacements} | " +
            $"To spawn: {replacementsToSpawn}"
        );

        for (int i = 0; i < replacementsToSpawn; i++)
        {
            if (currentState != DayState.Running)
                yield break;

            CustomerController customer = null;

            while (customer == null &&
                   currentState == DayState.Running)
            {
                customer = customerSpawner.TrySpawnCustomer();

                if (customer == null)
                    yield return null;
            }

            if (currentState != DayState.Running)
                yield break;

            replacementCustomersSpawned++;

            Debug.Log(
                $"Replacement customer spawned: " +
                $"{replacementCustomersSpawned}/{replacementsToSpawn}"
            );

            if (i < replacementsToSpawn - 1 &&
                replacementSpawnInterval > 0f)
            {
                yield return new WaitForSeconds(
                    replacementSpawnInterval
                );
            }
        }

        // Telafi müþterilerinin de sonuçlanmasýný bekle.
        while (currentState == DayState.Running &&
               customerManager.PendingCustomerCount > 0)
        {
            yield return null;
        }

        if (currentState == DayState.Running)
        {
            Debug.Log(
                $"Replacement phase completed | " +
                $"Served: {customerManager.ServedCount} | " +
                $"Fled: {customerManager.FledEncounterCount} | " +
                $"Replacements: {replacementCustomersSpawned}"
            );
        }
    }


    private IEnumerator WaitForRestaurantToEmpty()
    {
        Debug.Log("Waiting for remaining customers to leave.");

        while (currentState == DayState.Running &&
               customerManager.ActiveCustomerCount > 0)
        {
            yield return null;
        }

        if (currentState == DayState.Running)
        {
            Debug.Log("Restaurant is empty.");
        }
    }


    private void EvaluateDayResult()
    {
        if (currentState != DayState.Closing)
            return;

        int required = dayConfig.requiredSuccessfulServes;
        int served = customerManager.ServedCount;

        Debug.Log(
            $"Day {dayConfig.dayNumber} Results | " +
            $"Served: {served}/{required} | " +
            $"Wrong: {customerManager.WrongOrderCount} | " +
            $"Failed: {customerManager.OrderFailedCount} | " +
            $"Dirty Table: {customerManager.DirtyTableTimeoutCount} | " +
            $"Fled: {customerManager.FledEncounterCount} | " +
            $"Replacements: {replacementCustomersSpawned}"
        );

        if (served >= required)
        {
            CompleteDay();
        }
        else
        {
            FailDay();
        }
    }


    private void OnEncounterCompleted()
    {
        encounterCompleted = true;
    }

    public void BeginClosing()
    {
        if (currentState != DayState.Running)
            return;

        ChangeState(DayState.Closing);
    }

    public void CompleteDay()
    {
        if (currentState != DayState.Closing)
            return;

        ChangeState(DayState.Completed);

        Debug.Log(
            $"Day {dayConfig.dayNumber} completed."
        );
    }

    public void FailDay()
    {
        if (currentState == DayState.Completed ||
            currentState == DayState.Failed)
            return;

        ChangeState(DayState.Failed);

        if (encounterManager != null)
        {
            encounterManager.EncounterCompleted -=
                OnEncounterCompleted;
        }

        StopAllCoroutines();

        Debug.Log(
            $"Day {dayConfig.dayNumber} failed."
        );
    }

    private void OnDestroy()
    {
        if (encounterManager != null)
        {
            encounterManager.EncounterCompleted -=
                OnEncounterCompleted;
        }
    }

    private void ChangeState(DayState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
        DayStateChanged?.Invoke(currentState);
    }
}
