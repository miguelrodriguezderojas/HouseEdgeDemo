using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCBettingController : MonoBehaviour
{
    public NPC npc {  get; private set; }

    public NPCBetState State { get; private set; }

    public NPCBet ActiveBet { get; private set; }

    private NPCBet requestedBet;

    private HashSet<ManagedBet> rejectedBets = new();

    [SerializeField]
    private NPCBetUI betUI;

    [SerializeField]
    private AudioClip hmmClip;

    private IEnumerator deactivateBetUICoroutine;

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

    public bool IsRequestingBet()
    {
        if(State == NPCBetState.RequestingBet && requestedBet != null)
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

    public void AllPlayersBetsRejected()
    {
        betUI.gameObject.SetActive(true);
        betUI.SetBetsRejectedUI();

        deactivateBetUICoroutine = DeactivateBetUI(5f);
        StartCoroutine(deactivateBetUICoroutine);
    }

    IEnumerator DeactivateBetUI(float timer)
    {
        yield return new WaitForSeconds(timer);

        betUI.gameObject.SetActive(false);
    }

    public void RequestPlaceBet(NPCBet bet)
    {
        State = NPCBetState.RequestingBet;
        requestedBet = bet;

        LoadRequestBetUI();

        npc.Brain.EnterStandTowardsPlayer(30f);

        AudioManager.Instance.PlayClipOneShot(hmmClip);
    }

    public void AcceptRequestedBet()
    {
        if (requestedBet == null)
            return;

        ActiveBet = requestedBet;
        requestedBet = null;
        State = NPCBetState.ActiveBet;

        BettingManager.Instance.PlaceNpcBet(ActiveBet);

        betUI.gameObject.SetActive(true);
        betUI.SetPlacedUI();

        npc.Brain.StartWandering();
    }

    public void RejectRequestedBet()
    {
        if(requestedBet == null) 
            return;

        requestedBet = null;
        State = NPCBetState.Available;

        betUI.gameObject.SetActive(false);

        npc.Brain.StartWandering();
    }

    public void SetWaitingForPayment()
    {
        State = NPCBetState.WaitingForPayment;

        npc.Brain.StartSearchingPlayer();

        betUI.SetPendingPaymentUI();
    }

    public void FinishBet()
    {
        ActiveBet = null;
        State = NPCBetState.Available;

        betUI.gameObject.SetActive(false);
    }

    private void LoadRequestBetUI()
    {
        betUI.gameObject.SetActive(true);

        betUI.SetRequestedUI();

        LoadBetUI();
    }

    private void LoadBetUI()
    {
        betUI.gameObject.SetActive(true);

        string playDay = requestedBet.ManagedBet.SportEvent.Day.ToString();
        betUI.SetPlayDayText(playDay);

        string playHour = GameCalendarUtility.GetFormattedHour(requestedBet.ManagedBet.SportEvent.Hour);
        betUI.SetPlayHourText(playHour);

        betUI.SetHomeTeamBadge(requestedBet.ManagedBet.SportEvent.HomeTeam.TeamBadge);

        betUI.SetAwayTeamBadge(requestedBet.ManagedBet.SportEvent.AwayTeam.TeamBadge);

        string teamName = requestedBet.SelectedWinner == SportEventWinner.Home ? requestedBet.ManagedBet.SportEvent.HomeTeam.TeamName : requestedBet.ManagedBet.SportEvent.AwayTeam.TeamName;
        betUI.SetPlacedTeamText(teamName);

        Sprite placedBadge = requestedBet.SelectedWinner == SportEventWinner.Home ? requestedBet.ManagedBet.SportEvent.HomeTeam.TeamBadge : requestedBet.ManagedBet.SportEvent.AwayTeam.TeamBadge;
        betUI.SetPlacedBadge(placedBadge);

        betUI.SetPlacedOdds(requestedBet.Odds.ToString());

        betUI.SetPlacedAmount(requestedBet.BetAmount.ToString());

        betUI.SetPotentialEarningsText(requestedBet.PotentialWinnings.ToString());

        EventBetBalance balance = BettingManager.Instance.CalculateEventBalance(requestedBet.ManagedBet.SportEvent, requestedBet);

        betUI.SetHomeWinBalance(balance.HomeBalance.ToString());
        betUI.SetAwayWinBalance(balance.AwayBalance.ToString());
    }
}

public enum NPCBetState
{
    Available,
    ActiveBet,
    WaitingForPayment,
    RequestingBet
}