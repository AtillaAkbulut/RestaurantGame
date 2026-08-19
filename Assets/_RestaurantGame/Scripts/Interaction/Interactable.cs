using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [SerializeField] private string interactionText = "Interact";

    public string InteractionText => interactionText;

    public abstract void Interact(PlayerInteractor interactor);
}