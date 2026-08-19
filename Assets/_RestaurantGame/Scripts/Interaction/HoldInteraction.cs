using System;
using UnityEngine;

public class HoldInteraction : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float requiredDuration = 4f;

    [Tooltip("Tamamlandýktan sonra tuþ hâlâ basýlýysa progress yeniden baþlar.")]
    [SerializeField] private bool repeatWhileHeld;

    private float currentProgress;
    private bool isHolding;

    public float RequiredDuration => requiredDuration;
    public float CurrentProgress => currentProgress;
    public bool IsHolding => isHolding;

    public float NormalizedProgress
    {
        get
        {
            if (requiredDuration <= 0f)
                return 0f;

            return Mathf.Clamp01(
                currentProgress / requiredDuration
            );
        }
    }

    public event Action Completed;

    private void Update()
    {
        if (!isHolding)
            return;

        currentProgress += Time.deltaTime;

        if (currentProgress < requiredDuration)
            return;

        currentProgress = requiredDuration;

        Completed?.Invoke();

        // Completed event'i sýrasýnda baþka sistem End() çaðýrmýþ olabilir.
        if (!isHolding)
            return;

        if (repeatWhileHeld)
        {
            // E hâlâ basýlý.
            // Yeni iþlem direkt baþlar.
            currentProgress = 0f;
        }
        else
        {
            isHolding = false;
        }
    }

    public void Begin()
    {
        if (isHolding)
            return;

        isHolding = true;
        currentProgress = 0f;
    }

    public void End()
    {
        isHolding = false;
        currentProgress = 0f;
    }

    public void ResetProgress()
    {
        isHolding = false;
        currentProgress = 0f;
    }
}