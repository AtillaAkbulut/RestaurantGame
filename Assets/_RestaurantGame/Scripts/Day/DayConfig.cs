using System;
using System.Collections.Generic;
using UnityEngine;

public enum DayEventType
{
    CustomerWave,
    Encounter
}

[Serializable]
public class DayEventConfig
{
    [Header("Event")]
    public DayEventType eventType;

    [Header("Customer Wave")]
    [Min(1)] public int customerCount = 1;
    [Min(0f)] public float spawnInterval = 15f;

    [Header("Encounter")]
    [Min(0)] public int frontEnemyCount = 2;
    [Min(0)] public int backEnemyCount = 0;

    [Header("Hybrid Encounter Trigger")]
    [Min(0f)] public float minimumDayTime = 60f;
    [Min(0f)] public float maximumDayTime = 100f;
    [Min(0)] public int requiredSuccessfulServes = 1;
}

[CreateAssetMenu(
    fileName = "DayConfig",
    menuName = "Restaurant Game/Day Config"
)]
public class DayConfig : ScriptableObject
{
    [Header("Day")]
    [Min(1)] public int dayNumber = 1;

    [Header("Goals")]
    [Min(0)] public int requiredSuccessfulServes = 3;
    [Min(0)] public int maxReplacementCustomers = 2;

    [Header("Event Sequence")]
    public List<DayEventConfig> events = new();
}