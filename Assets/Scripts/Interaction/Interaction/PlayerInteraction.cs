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

    private IHighlightable currentHighlighted;

    [HideInInspector]
    public Player player;

    private void OnEnable()
    {
        InputManager.Instance.Actions.Player.Interact.performed += InteractRequest;
    }

    private void OnDisable()
    {
        InputManager.Instance.Actions.Player.Interact.performed -= InteractRequest;
    }

    private void InteractRequest(InputAction.CallbackContext ctx)
    {
        if (currentInteractable == null) return;
        currentInteractable.Interact(this.player);
    }  

    private void Update()
    {
        //CheckInteraction();
        //CheckHighlight();
        CheckTarget();
    }

    private void CheckTarget()
    {
        Ray ray = new(playerCamera.transform.position, playerCamera.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionMask))
        {
            SetCurrentHighlightable(null);
            currentInteractable = null;
            return;
        }

        SetCurrentHighlightable(hit.collider.GetComponentInParent<IHighlightable>());

        currentInteractable = hit.collider.GetComponentInParent<IInteractable>();
    }

    //private void CheckInteraction()
    //{
    //    Ray ray = new(playerCamera.transform.position, playerCamera.transform.forward);

    //    if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionMask))
    //    {
    //        currentInteractable = null;
    //        return;
    //    }        

    //    IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
    //    if (interactable == null)
    //    {
    //        currentInteractable = null;
    //        return;
    //    }
            
    //    if (interactable != currentInteractable)
    //        currentInteractable = interactable;
    //}

    //private void CheckHighlight()
    //{
    //    IHighlightable highlightable = null;

    //    Ray ray = new(playerCamera.transform.position, playerCamera.transform.forward);

    //    if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionMask))
    //    {
    //        highlightable = hit.collider.GetComponentInParent<IHighlightable>();
    //    }

    //    SetCurrentHighlightable(highlightable);
    //}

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
}