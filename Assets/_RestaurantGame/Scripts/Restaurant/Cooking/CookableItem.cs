using System;
using UnityEngine;



public enum CookingState
{
    Raw,
    Cooked,
    Burnt
}

public class CookableItem : MonoBehaviour
{
    [SerializeField] private CookingDefinition cookingDefinition;

    private float currentCookTime;

    public float CurrentCookTime => currentCookTime;
    public CookingDefinition Definition => cookingDefinition;

    private bool isHeating;

    public bool IsHeating => isHeating;

    public void SetHeating(bool heating)
    {
        isHeating = heating;
    }

    private void Update()
    {
        //Debug.Log($"{name} | {CurrentState} | {CurrentCookTime:F1}");
    }
    public CookingState CurrentState
    {
        get
        {
            if (currentCookTime >= cookingDefinition.BurntAt)
                return CookingState.Burnt;

            if (currentCookTime >= cookingDefinition.CookedAt)
                return CookingState.Cooked;

            return CookingState.Raw;
        }
    }

    public float NormalizedProgress
    {
        get
        {
            if (cookingDefinition == null || cookingDefinition.BurntAt <= 0f)
                return 0f;

            return Mathf.Clamp01(
                currentCookTime / cookingDefinition.BurntAt
            );
        }
    }

    public event Action<CookingState> CookingStateChanged;

    public void ApplyHeat(float deltaTime)
    {
        if (cookingDefinition == null)
            return;

        if (CurrentState == CookingState.Burnt)
            return;

        CookingState previousState = CurrentState;

        currentCookTime += deltaTime;

        if (currentCookTime > cookingDefinition.BurntAt)
            currentCookTime = cookingDefinition.BurntAt;

        CookingState newState = CurrentState;

        if (newState != previousState)
            CookingStateChanged?.Invoke(newState);
    }


}