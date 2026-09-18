using UnityEngine;

public class CorpseDisposalPoint : Interactable
{
    public override void Interact(
        PlayerInteractor interactor)
    {
        if (interactor == null)
            return;

        PlayerCorpseCarryController
            corpseCarryController =
                interactor.GetComponentInParent<
                    PlayerCorpseCarryController>();

        if (corpseCarryController == null)
            return;

        if (!corpseCarryController.IsCarryingCorpse)
            return;

        EnemyCorpseController corpse =
            corpseCarryController.RemoveCurrentCorpse();

        if (corpse == null)
            return;

        Destroy(corpse.gameObject);
    }
}