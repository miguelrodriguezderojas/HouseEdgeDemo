using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;

    [Header("Settings")]
    [SerializeField] private float interactionDistance = 2f;
    [SerializeField] private LayerMask interactionMask;

    private IInteractable currentInteractable;
    private IRejectable currentRejectable;
    private IHoldInteractable currentHoldInteractable;

    private IHighlightable currentHighlighted;

    [HideInInspector]
    public Player player;

    private void OnEnable()
    {
        InputManager.Instance.Actions.Player.Interact.performed += InteractRequest;

        InputManager.Instance.Actions.Player.Reject.performed += RejectRequest;

        InputManager.Instance.Actions.Player.Interact.started += OnHoldInteractionStarted;
        InputManager.Instance.Actions.Player.Interact.canceled += OnHoldInteractionCanceled;
    }

    private void OnDisable()
    {
        InputManager.Instance.Actions.Player.Interact.performed -= InteractRequest;

        InputManager.Instance.Actions.Player.Reject.performed -= RejectRequest;

        InputManager.Instance.Actions.Player.Interact.started -= OnHoldInteractionStarted;
        InputManager.Instance.Actions.Player.Interact.canceled -= OnHoldInteractionCanceled;
    }

    private void InteractRequest(InputAction.CallbackContext ctx)
    {
        if (currentInteractable == null) return;

        if (!currentInteractable.CanInteract) return;

        currentInteractable.Interact(this.player);
    }  

    private void RejectRequest(InputAction.CallbackContext ctx)
    {
        if(currentRejectable == null) return;

        if (!currentRejectable.CanReject) return;

        currentRejectable.Reject(this.player);
    }

    private void OnHoldInteractionStarted(InputAction.CallbackContext ctx)
    {
        TryStartHoldInteraction();
    }

    private void OnHoldInteractionCanceled(InputAction.CallbackContext ctx)
    {
        StopHoldInteraction();
    }

    private void Update()
    {
        CheckTarget();
        CheckRejectable();
        UpdateHoldInteraction();
    }

    private void TryStartHoldInteraction()
    {
        Ray ray = new(playerCamera.transform.position, playerCamera.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionMask))
            return;

        IHoldInteractable holdInteractable = hit.collider.GetComponentInParent<IHoldInteractable>();

        if (holdInteractable == null)
            return;

        currentHoldInteractable = holdInteractable;

        currentHoldInteractable.StartInteraction(player);
    }

    private void StopHoldInteraction()
    {
        if (currentHoldInteractable == null)
            return;

        currentHoldInteractable.StopInteraction(player);

        currentHoldInteractable = null;
    }

    private void UpdateHoldInteraction()
    {
        if (currentHoldInteractable == null)
            return;

        currentHoldInteractable.UpdateInteraction(player);
    }

    private void CheckTarget()
    {
        Ray ray = new(playerCamera.transform.position, playerCamera.transform.forward);

        if(!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionMask))
        {
            SetCurrentHighlightable(null);
            currentInteractable = null;
            return;
        }

        IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

        bool interactableFound = interactable != null;

        if (!interactableFound)
        {
            SetCurrentHighlightable(null);
            currentInteractable = null;
            return;
        }
            
        if (!interactable.CanInteract)
        {
            SetCurrentHighlightable(null);
            currentInteractable = null;
            return;
        }

        SetCurrentHighlightable(hit.collider.GetComponentInParent<IHighlightable>());

        currentInteractable = interactable;
    }

    private void CheckRejectable()
    {
        Ray ray = new(playerCamera.transform.position, playerCamera.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionMask))
        {
            SetCurrentHighlightable(null);
            currentRejectable = null;
            return;
        }

        IRejectable rejectable = hit.collider.GetComponentInParent<IRejectable>();

        bool rejectableFound = rejectable != null;

        if (!rejectableFound)
        {
            currentRejectable = null;
            return;
        }

        if (!rejectable.CanReject)
        {
            currentRejectable = null;
        }

        currentRejectable = rejectable;
    }

    private void SetCurrentHighlightable(IHighlightable highlightable)
    {
        //si el item es el mismo, no hacemos nada
        if (highlightable == currentHighlighted)
            return;

        //si es distinto, siempre vamos a querer apagar el anterior si no era null
        if(currentHighlighted != null)
            currentHighlighted.Highlight(false);

        //si es distinto y el nuevo no es null, encendemos el nuevo
        if(highlightable != null)
            highlightable.Highlight(true);
        
        //si es distinto, siempre asignamos el nuevo item
        currentHighlighted = highlightable;
    }

    public Camera GetCamera()
    {
        return playerCamera;
    }
}