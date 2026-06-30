using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerItemHeldController : MonoBehaviour
{
    [SerializeField]
    private Transform holdParent;

    [SerializeField]
    private Transform dropOrigin;

    private Holdable currentHeldItem;

    [HideInInspector]
    public Player player;

    private void OnEnable()
    {
        InputManager.Instance.Actions.Player.Drop.performed += DropRequest;
        InputManager.Instance.Actions.Player.Attack.performed += UseItemRequest;
    }

    private void OnDisable()
    {
        InputManager.Instance.Actions.Player.Drop.performed -= DropRequest;
        InputManager.Instance.Actions.Player.Attack.performed -= UseItemRequest;
    }

    private void UseItemRequest(InputAction.CallbackContext ctx)
    {
        if (currentHeldItem == null) return;
        currentHeldItem.UseItem();
    }

    private void DropRequest(InputAction.CallbackContext ctx)
    {
        Drop();
    }

    private void Drop()
    {
        if (currentHeldItem == null)
            return;

        currentHeldItem.transform.SetParent(null);
        currentHeldItem.DropItem(dropOrigin);
        currentHeldItem = null;
    }

    public void PickUpItem(Holdable holdable)
    {
        if(currentHeldItem != null)
        {
            Drop();
        }

        currentHeldItem = holdable;

        holdable.transform.SetParent(holdParent);
        
        holdParent.localPosition = holdable.holdOffset.localPosition;
        holdParent.localRotation = holdable.holdOffset.localRotation;
        holdParent.localScale = holdable.holdOffset.localScale;
    }
}
