using UnityEngine;

public class TestInteractable : Interactable
{
    public override void Interact(PlayerInteractor interactor)
    {
        Debug.Log($"Interacted with {gameObject.name}");
    }
}