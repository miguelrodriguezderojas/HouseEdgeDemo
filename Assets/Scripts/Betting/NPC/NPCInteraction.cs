using UnityEngine;

public class NPCInteraction : MonoBehaviour, IInteractable, IRejectable
{
    private NPCBettingController npcBetting;

    public bool CanInteract => npcBetting.State != NPCBetState.ActiveBet;

    public bool CanReject => npcBetting.State == NPCBetState.RequestingBet;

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

        if (npcBetting.IsRequestingBet())
        {
            npcBetting.AcceptRequestedBet();
        }

        BettingManager.Instance.OfferBetsToNPC(npcBetting);
    }

    public void Reject(Player player)
    {
        if (npcBetting.IsRequestingBet())
        {
            npcBetting.RejectRequestedBet();
        }
    }
}