using System.Collections.Generic;
using UnityEngine;

public class NPCBettingController : MonoBehaviour
{
    public NPC npc {  get; private set; }

    public NPCBetState State { get; private set; }

    public NPCBet ActiveBet { get; private set; }

    private HashSet<ManagedBet> rejectedBets = new();

    [SerializeField]
    private NPCBetUI betUI;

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

        LoadBetUI();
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

    private void LoadBetUI()
    {
        betUI.gameObject.SetActive(true);

        string playDay = ActiveBet.ManagedBet.SportEvent.Day.ToString();
        betUI.SetPlayDayText(playDay);

        string playHour = GameCalendarUtility.GetFormattedHour(ActiveBet.ManagedBet.SportEvent.Hour);
        betUI.SetPlayHourText(playHour);

        betUI.SetHomeTeamText(ActiveBet.ManagedBet.SportEvent.HomeTeam.TeamName);
        betUI.SetHomeTeamBadge(ActiveBet.ManagedBet.SportEvent.HomeTeam.TeamBadge);

        betUI.SetAwayTeamText(ActiveBet.ManagedBet.SportEvent.AwayTeam.TeamName);
        betUI.SetAwayTeamBadge(ActiveBet.ManagedBet.SportEvent.AwayTeam.TeamBadge);

        Sprite placedBadge = ActiveBet.SelectedWinner == SportEventWinner.Home ? ActiveBet.ManagedBet.SportEvent.HomeTeam.TeamBadge : ActiveBet.ManagedBet.SportEvent.AwayTeam.TeamBadge;
        betUI.SetPlacedBadge(placedBadge);

        betUI.SetPlacedOdds(ActiveBet.Odds.ToString());

        betUI.SetPlacedAmount(ActiveBet.BetAmount.ToString());

        betUI.SetPotentialEarningsText(ActiveBet.PotentialWinnings.ToString());
    }
}

public enum NPCBetState
{
    Available,
    ActiveBet,
    WaitingForPayment
}