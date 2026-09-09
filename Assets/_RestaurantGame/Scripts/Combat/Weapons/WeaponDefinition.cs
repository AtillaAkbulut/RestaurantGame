//WeaponDefinition

using UnityEngine;

[CreateAssetMenu(
    fileName = "NewWeapon",
    menuName = "Restaurant Game/Combat/Weapon Definition"
)]
public class WeaponDefinition : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string weaponName;

    [Header("Combat")]
    [SerializeField] private float damage = 40f;
    [SerializeField] private float fireInterval = 0.35f;
    [SerializeField] private float range = 20f;

    [Header("Ammo")]
    [SerializeField] private int startingAmmo = 7;

    public string WeaponName => weaponName;
    public float Damage => damage;
    public float FireInterval => fireInterval;
    public float Range => range;
    public int StartingAmmo => startingAmmo;
}