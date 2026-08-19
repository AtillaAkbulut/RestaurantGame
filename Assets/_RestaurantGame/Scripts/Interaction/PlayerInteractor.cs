using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Transform interactionOrigin;
    [SerializeField] private float interactionRadius = 1.5f;
    [SerializeField] private LayerMask interactableLayer;

    [Header("UI")]
    [SerializeField] private InteractionPromptUI promptUI;

    [SerializeField] private PlayerInput playerInput;

    private InputAction interactAction;
    private IHoldInteractable activeHoldInteractable;

    

    private Interactable currentInteractable;

    private void Awake()
    {
        interactAction = playerInput.actions["Interact"];
    }


    private void Update()
    {
        FindBestInteractable();

        CancelHoldIfTargetLost();

        UpdatePrompt();
    }

    private void OnEnable()
    {
        if (interactAction == null)
            return;

        interactAction.started += OnInteractStarted;
        interactAction.canceled += OnInteractCanceled;
    }

    private void OnDisable()
    {
        if (interactAction == null)
            return;

        interactAction.started -= OnInteractStarted;
        interactAction.canceled -= OnInteractCanceled;
    }

    private void OnInteractStarted(InputAction.CallbackContext context)
    {
        if (currentInteractable == null)
            return;

        IHoldInteractable holdInteractable =
            currentInteractable as IHoldInteractable;

        if (holdInteractable != null &&
            holdInteractable.CanStartHold(this))
        {
            activeHoldInteractable = holdInteractable;
            activeHoldInteractable.BeginHold(this);
            return;
        }

        currentInteractable.Interact(this);
    }

    private void OnInteractCanceled(InputAction.CallbackContext context)
    {
        if (activeHoldInteractable == null)
            return;

        activeHoldInteractable.EndHold(this);
        activeHoldInteractable = null;
    }


    private void FindBestInteractable()
    {
        Collider[] hits = Physics.OverlapSphere(
            interactionOrigin.position,
            interactionRadius,
            interactableLayer
        );

        Interactable bestInteractable = null;
        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            Interactable interactable =
                hit.GetComponentInParent<Interactable>();

            if (interactable == null)
                continue;

            float distance = Vector3.Distance(
                interactionOrigin.position,
                interactable.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                bestInteractable = interactable;
            }
        }

        currentInteractable = bestInteractable;
    }

    private void CancelHoldIfTargetLost()
    {
        if (activeHoldInteractable == null)
            return;

        MonoBehaviour holdBehaviour =
            activeHoldInteractable as MonoBehaviour;

        if (holdBehaviour != null &&
            currentInteractable == holdBehaviour.GetComponent<Interactable>())
            return;

        activeHoldInteractable.EndHold(this);
        activeHoldInteractable = null;
    }

    private void UpdatePrompt()
    {
        if (currentInteractable == null)
        {
            promptUI.Hide();
            return;
        }

        promptUI.Show($"E - {currentInteractable.InteractionText}");
    }

    private void OnDrawGizmosSelected()
    {
        if (interactionOrigin == null)
            return;

        Gizmos.DrawWireSphere(
            interactionOrigin.position,
            interactionRadius
        );
    }
}