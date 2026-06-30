using UnityEngine;

public class Player : MonoBehaviour
{
    private PlayerController playerController;

    public PlayerController PlayerController => playerController;

    private PlayerInteraction playerInteraction;

    public PlayerInteraction PlayerInteraction => playerInteraction;

    private PlayerItemHeldController heldController;

    public PlayerItemHeldController HeldController => heldController;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerController.player = this;

        playerInteraction = GetComponent<PlayerInteraction>();
        playerInteraction.player = this;

        heldController = GetComponent<PlayerItemHeldController>();
        heldController.player = this;
    }
}
