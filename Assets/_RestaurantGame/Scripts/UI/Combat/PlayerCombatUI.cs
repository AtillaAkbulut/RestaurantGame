using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCombatUI : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private HealthComponent playerHealth;
    [SerializeField] private Slider healthSlider;

    [Header("Ammo")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private TMP_Text ammoText;

    [Header("Slots")]
    [SerializeField] private PlayerEquipmentController equipmentController;
    [SerializeField] private Image weaponSlotBackground;
    [SerializeField] private Image carrySlotBackground;

    [SerializeField] private float activeSlotAlpha = 1f;
    [SerializeField] private float inactiveSlotAlpha = 0.35f;

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged += OnHealthChanged;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged -= OnHealthChanged;
    }

    private void Start()
    {
        RefreshHealth();
    }

    private void Update()
    {
        RefreshAmmo();
        RefreshSlots();
    }

    private void OnHealthChanged(float current, float max)
    {
        if (healthSlider == null)
            return;

        healthSlider.value =
            max > 0f ? current / max : 0f;
    }

    private void RefreshHealth()
    {
        if (playerHealth == null ||
            healthSlider == null)
            return;

        healthSlider.value =
            playerHealth.MaxHealth > 0f
            ? playerHealth.CurrentHealth / playerHealth.MaxHealth
            : 0f;
    }

    private void RefreshAmmo()
    {
        if (ammoText == null ||
            weaponController == null)
            return;

        ammoText.text =
            weaponController.CurrentAmmo.ToString();
    }

    private void RefreshSlots()
    {
        if (equipmentController == null)
            return;

        SetImageAlpha(
            weaponSlotBackground,
            equipmentController.IsWeaponMode
                ? activeSlotAlpha
                : inactiveSlotAlpha
        );

        SetImageAlpha(
            carrySlotBackground,
            equipmentController.IsCarryMode
                ? activeSlotAlpha
                : inactiveSlotAlpha
        );
    }

    private void SetImageAlpha(Image image, float alpha)
    {
        if (image == null)
            return;

        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }
}