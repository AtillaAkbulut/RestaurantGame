using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCookingDefinition",
    menuName = "Restaurant Game/Cooking/Cooking Definition"
)]
public class CookingDefinition : ScriptableObject
{
    [Header("Timing")]
    [SerializeField] private float cookedAt = 8f;
    [SerializeField] private float burntAt = 14f;

    public float CookedAt => cookedAt;
    public float BurntAt => burntAt;
}