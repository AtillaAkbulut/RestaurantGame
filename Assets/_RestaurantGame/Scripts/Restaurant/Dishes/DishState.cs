using System;
using UnityEngine;

public enum DishCleanliness
{
    Clean,
    Dirty
}

public class DishState : MonoBehaviour
{
    [SerializeField]
    private DishCleanliness cleanliness =
        DishCleanliness.Clean;

    public DishCleanliness Cleanliness => cleanliness;
    public bool IsClean => cleanliness == DishCleanliness.Clean;
    public bool IsDirty => cleanliness == DishCleanliness.Dirty;

    public event Action<DishCleanliness> CleanlinessChanged;

    public void SetDirty()
    {
        SetCleanliness(DishCleanliness.Dirty);
    }

    public void SetClean()
    {
        SetCleanliness(DishCleanliness.Clean);
    }

    private void SetCleanliness(DishCleanliness newCleanliness)
    {
        if (cleanliness == newCleanliness)
            return;

        cleanliness = newCleanliness;
        CleanlinessChanged?.Invoke(cleanliness);
    }
}