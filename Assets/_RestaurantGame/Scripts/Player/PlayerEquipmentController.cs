using UnityEngine;

public enum EquipmentSlot
{
    Weapon = 1,
    Carry = 2
}

public class PlayerEquipmentController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerCarryController carryController;
    [SerializeField] private PlayerCorpseCarryController corpseCarryController;
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private PlayerAnimationController animationController;



    [SerializeField] private EquipmentSlot activeSlot;

    [Header("Starting Slot")]
    [SerializeField]
    private EquipmentSlot startingSlot =
        EquipmentSlot.Carry;

    

    public EquipmentSlot ActiveSlot => activeSlot;
    public bool IsWeaponMode =>
        activeSlot == EquipmentSlot.Weapon;

    public bool IsCarryMode =>
        activeSlot == EquipmentSlot.Carry;

    private void Start()
    {
        SwitchTo(startingSlot);
    }

    public void SwitchToWeapon()
    {
        SwitchTo(EquipmentSlot.Weapon);
    }

    public void SwitchToCarry()
    {
        SwitchTo(EquipmentSlot.Carry);
    }

    private void SwitchTo(EquipmentSlot slot)
    {
        if (activeSlot == slot)
            return;

        activeSlot = slot;

        if (slot == EquipmentSlot.Weapon)
        {
            if (corpseCarryController != null &&
                corpseCarryController.IsCarryingCorpse)
            {
                corpseCarryController.DropCorpse();
            }

            if (carryController != null &&
                carryController.IsCarrying)
            {
                carryController.DropCurrentItem();
            }

            if (weaponController != null)
            {
                weaponController.SetEquipped(true);
            }

            if (animationController != null)
            {
                animationController.SetWeaponEquipped(
                    true
                );
            }
        }
        else
        {
            if (weaponController != null)
                weaponController.SetEquipped(false);

            if (animationController != null)
                animationController.SetWeaponEquipped(false);
        }
    }
}