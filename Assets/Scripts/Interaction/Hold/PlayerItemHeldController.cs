using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerItemHeldController : MonoBehaviour
{
    [SerializeField]
    public Transform holdParent;

    [SerializeField]
    private Transform dropOrigin;

    private Holdable currentHeldItem;

    [HideInInspector]
    public Player player;

    private void OnEnable()
    {
        InputManager.Instance.Actions.Player.Drop.performed += DropRequest;
        InputManager.Instance.Actions.Player.Attack.performed += UseItemRequest;
        InputManager.Instance.Actions.Player.AlternativeAttack.performed += AlternativeUseItemRequest;
    }

    private void OnDisable()
    {
        InputManager.Instance.Actions.Player.Drop.performed -= DropRequest;
        InputManager.Instance.Actions.Player.Attack.performed -= UseItemRequest;
        InputManager.Instance.Actions.Player.AlternativeAttack.performed -= AlternativeUseItemRequest;
    }

    private void UseItemRequest(InputAction.CallbackContext ctx)
    {
        if (currentHeldItem == null) return;
        currentHeldItem.UseItem(player);
    }

    private void AlternativeUseItemRequest(InputAction.CallbackContext ctx)
    {
        if (currentHeldItem == null) return;
        currentHeldItem.AlternativeUseItem(player);
    }

    private void DropRequest(InputAction.CallbackContext ctx)
    {
        UnequipItem(true);
    }

    private void Drop()
    {
        currentHeldItem.DropItem(player, dropOrigin);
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

        holdable.isHeld = true;
    }

    public void UnequipItem(bool drop)
    {
        if (currentHeldItem == null)
            return;

        currentHeldItem.transform.SetParent(null);
        if (drop)
        {
            currentHeldItem.DropItem(player, dropOrigin);
        }
        currentHeldItem.isHeld = false;
        currentHeldItem = null;
    }
}
