
using System;
using UnityEngine;

public enum VegetableState
{
    Whole,
    Chopped
}

public class VegetableItem : MonoBehaviour
{
    public VegetableState CurrentState { get; private set; }
        = VegetableState.Whole;

    public event Action<VegetableState> StateChanged;

    public void Chop()
    {
        if (CurrentState != VegetableState.Whole)
            return;

        CurrentState = VegetableState.Chopped;

        StateChanged?.Invoke(CurrentState);

        Debug.Log("[SALAD] Vegetable chopped.");
    }
}
