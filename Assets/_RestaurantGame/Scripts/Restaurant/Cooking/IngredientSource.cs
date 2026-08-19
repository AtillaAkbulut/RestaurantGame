using UnityEngine;

public class IngredientSource : Interactable
{
    [SerializeField] private Carryable itemPrefab;

    public override void Interact(PlayerInteractor interactor)
    {
        PlayerCarryController carryController =
            interactor.GetComponent<PlayerCarryController>();

        if (carryController == null)
            return;

        Carryable spawnedItem = Instantiate(
            itemPrefab,
            transform.position,
            Quaternion.identity
        );

        carryController.TryPickup(spawnedItem);
    }
}