using UnityEngine;

public class NPCInteraction : MonoBehaviour, IInteractable
{
    private NPCBettingController npcBetting;

    public bool CanInteract => true;

    private void Awake()
    {
        npcBetting = GetComponent<NPCBettingController>();
    }

    public void Interact(Player player)
    {
        if (npcBetting.ClaimsPayment())
        {
            BettingManager.Instance.PayNPC(npcBetting);
            return;
        }

        if (npcBetting.HasActiveBet())
        {
            Debug.Log("NPC already has an active bet.");
            return;
        }

        BettingManager.Instance.OfferBetsToNPC(npcBetting);
    }
}