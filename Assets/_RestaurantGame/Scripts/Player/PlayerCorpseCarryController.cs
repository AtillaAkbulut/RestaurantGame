using UnityEngine;

public class PlayerCorpseCarryController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform corpseCarryPoint;

    [SerializeField]
    private Transform corpseDropPoint;

    [SerializeField]
    private PlayerCarryController carryController;

    [SerializeField]
    private PlayerEquipmentController equipmentController;

    private EnemyCorpseController currentCorpse;

    public bool IsCarryingCorpse =>
        currentCorpse != null;

    public EnemyCorpseController CurrentCorpse =>
        currentCorpse;

    private void Awake()
    {
        if (carryController == null)
        {
            carryController =
                GetComponent<PlayerCarryController>();
        }

        if (equipmentController == null)
        {
            equipmentController =
                GetComponent<PlayerEquipmentController>();
        }
    }

    public bool TryPickupCorpse(
        EnemyCorpseController corpse)
    {
        if (corpse == null)
            return false;

        if (!corpse.IsCorpse)
            return false;

        if (corpse.IsBeingCarried)
            return false;

        if (currentCorpse != null)
            return false;

        if (corpseCarryPoint == null)
            return false;

        // Normal carry item varsa önce býrak.
        if (carryController != null &&
            carryController.IsCarrying)
        {
            carryController.DropCurrentItem();
        }

        // Weapon modundaysak Carry moduna dön.
        if (equipmentController != null)
        {
            equipmentController.SwitchToCarry();
        }

        currentCorpse = corpse;

        currentCorpse.AttachToPlayer(
            corpseCarryPoint
        );

        return true;
    }

    public void DropCorpse()
    {
        if (currentCorpse == null)
            return;

        EnemyCorpseController corpseToDrop =
            currentCorpse;

        currentCorpse = null;

        Vector3 dropPosition =
            corpseDropPoint != null
                ? corpseDropPoint.position
                : transform.position +
                  transform.forward;

        corpseToDrop.DropCorpse(
            dropPosition
        );
    }

    public EnemyCorpseController RemoveCurrentCorpse()
    {
        if (currentCorpse == null)
            return null;

        EnemyCorpseController corpse =
            currentCorpse;

        currentCorpse = null;

        return corpse;
    }


}