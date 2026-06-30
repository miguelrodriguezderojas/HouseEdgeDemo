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
        CheckInteraction();
    }

    private void CheckInteraction()
    {
        Ray ray = new(playerCamera.transform.position, playerCamera.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionMask))
        {
            currentInteractable = null;
            return;
        }        

        IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
        if (interactable == null)
        {
            currentInteractable = null;
            return;
        }
            
        if (interactable != currentInteractable)
            currentInteractable = interactable;
    }
}