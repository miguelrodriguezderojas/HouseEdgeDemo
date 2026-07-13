using System.Collections.Generic;
using UnityEngine;

public class NPCBettingController : MonoBehaviour
{
    public NPC npc {  get; private set; }

    public NPCBetState State { get; private set; }

    public NPCBet ActiveBet { get; private set; }

    private HashSet<ManagedBet> rejectedBets = new();

    private void Awake()
    {
        npc = GetComponent<NPC>();

        State = NPCBetState.Available;
    }

    public bool CanBet()
    {
        if(State  == NPCBetState.Available)
            return true;

        return false;
    }

    public bool ClaimsPayment()
    {
        if (State == NPCBetState.WaitingForPayment)
            return true;

        return false;
    }

    public bool HasActiveBet()
    {
        if (State == NPCBetState.ActiveBet)
            return true;

        return false;
    }

    public bool HasRejectedBet(ManagedBet bet)
    {
        return rejectedBets.Contains(bet);
    }

    public void RejectBet(ManagedBet bet)
    {
        rejectedBets.Add(bet);
    }

    public void PlaceBet(NPCBet bet)
    {
        ActiveBet = bet;
        State = NPCBetState.ActiveBet;
    }

    public void SetWaitingForPayment()
    {
        State = NPCBetState.WaitingForPayment;

        npc.Brain.StartSearchingPlayer();
    }

    public void FinishBet()
    {
        ActiveBet = null;
        State = NPCBetState.Available;
    }

    
}

public enum NPCBetState
{
    Available,
    ActiveBet,
    WaitingForPayment
}