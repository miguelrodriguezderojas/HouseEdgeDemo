using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BettingManager : MonoBehaviour, IGameSystem
{
    public static BettingManager Instance;

    private readonly List<ManagedBet> managedBets = new();

    public IReadOnlyList<ManagedBet> ManagedBets => managedBets;

    private List<NPCBet> activeBets = new();

    private List<NPCBet> pendingPayments = new();

    private NPCBetSelector npcBetSelector;

    public event Action OnNewBetManaged;

    public int baseBetInterest = 30;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);

        npcBetSelector = new NPCBetSelector();
    }

    public IEnumerator Initialize()
    {
        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        SportsEventsManager.Instance.OnSportEventResolved += OnSportEventResolved;
        yield break;
    }

    public ManagedBet StartManagingBet(SportEventData sportEvent)
    {
        if (IsManagingBet(sportEvent))
            return null;

        ManagedBet managedEvent = new(sportEvent);

        managedBets.Add(managedEvent);
        OnNewBetManaged?.Invoke();

        return managedEvent;
    }

    public void RemoveManagedBet(ManagedBet managedBet)
    {
        if (!managedBets.Contains(managedBet))
            return;

        managedBets.Remove(managedBet);
    }

    public bool IsManagingBet(SportEventData sportEvent)
    {
        return managedBets.Any(x => x.SportEvent == sportEvent);
    }

    public string GetManagedBetsDebugString()
    {
        if (managedBets.Count == 0)
            return "No managed bets.";

        return string.Join(
            "\n",
            managedBets.Select(bet =>
            {
                return
                    $"{bet.SportEvent.HomeTeam.TeamName} vs {bet.SportEvent.AwayTeam.TeamName} \n" +
                    $"Day: {bet.SportEvent.Day} {bet.SportEvent.Hour}:00 \n" +
                    $"Real Probabilities: Home {bet.SportEvent.MatchProbabilities.HomeWinProbability * 100f}% - {bet.SportEvent.MatchProbabilities.AwayWinProbability * 100f}% Away \n" +
                    $"Expected Probabilities: Home {bet.ExpectedProbabilities.HomeWinProbability * 100f}% - {bet.ExpectedProbabilities.AwayWinProbability * 100f}% Away \n" +
                    $"Odds: Home {bet.HomeOfferedOdds} - {bet.AwayOfferedOdds} Away \n" +
                    $"Risk: {bet.RiskLevel} \n" + 
                    $"Interest: {bet.PublicInterest} \n" +
                    $"State: {bet.State}";
            })
        );
    }

    public void OfferBetsToNPC(NPCBettingController npcBetting)
    {
        if (!npcBetting.CanBet())
            return;

        if (ManagedBets.Count <= 0)
        {
            npcBetting.AllPlayersBetsRejected();
            return;
        }

        ManagedBet selectedBet = npcBetSelector.SelectBet(npcBetting, ManagedBets);

        if (selectedBet == null)
        {
            npcBetting.AllPlayersBetsRejected();
            return;
        }

        NPCBet npcBetRequest = CreateNPCBet(npcBetting,selectedBet);

        npcBetting.RequestPlaceBet(npcBetRequest);
    }

    public void PlaceNpcBet(NPCBet bet)
    {
        activeBets.Add(bet);

        EconomyManager.Instance.Receive(bet.BetAmount);
    }

    private NPCBet CreateNPCBet(NPCBettingController npcBetting,ManagedBet managedBet)
    {
        SportEventWinner selectedWinner = SelectWinner(managedBet);

        int amount = CalculateBetAmount(npcBetting);

        float odds = managedBet.GetOdds(selectedWinner);

        return new NPCBet(
            npcBetting.npc,
            managedBet,
            selectedWinner,
            amount,
            odds);
    }

    private void OnSportEventResolved(SportEventData sportEvent)
    {
        List<NPCBet> eventBets = activeBets
            .Where(bet => bet.ManagedBet.SportEvent == sportEvent)
            .ToList();

        foreach (NPCBet npcBet in eventBets)
        {
            ResolveNPCBet(npcBet);
        }

        ManagedBet managedBet = managedBets.Where(managedBet => managedBet.SportEvent == sportEvent).FirstOrDefault();

        if (managedBet == null)
            return;

        managedBet.CloseManagedBet();
    }

    private void ResolveNPCBet(NPCBet npcBet)
    {
        bool hasWon =
            npcBet.SelectedWinner ==
            npcBet.ManagedBet.SportEvent.Result.Winner;

        NPCBettingController npcBetting = npcBet.NPC.GetComponent<NPCBettingController>();

        if (hasWon)
        {
            npcBetting.SetWaitingForPayment();

            pendingPayments.Add(npcBet);
        }
        else
        {
            npcBetting.FinishBet();
        }

        activeBets.Remove(npcBet);
    }

    private SportEventWinner SelectWinner(ManagedBet managedBet)
    {
        float homeWinProbability = managedBet.SportEvent.MatchProbabilities.HomeWinProbability;

        float roll = UnityEngine.Random.Range(0f, 1f);

        if (roll <= homeWinProbability)
            return SportEventWinner.Home;

        return SportEventWinner.Away;
    }

    private int CalculateBetAmount(NPCBettingController npcBetting)
    {
        return UnityEngine.Random.Range(50, 500);
    }

    public void PayNPC(NPCBettingController controller)
    {
        EconomyManager.Instance.Pay(controller.ActiveBet.PotentialWinnings);
        controller.FinishBet();
        activeBets.Remove(controller.ActiveBet);
        controller.npc.Brain.ExitSearchingPlayer();
    }

    public EventBetBalance CalculateEventBalance(SportEventData sportEvent, NPCBet previewBet = null)
    {
        List<NPCBet> eventBets = activeBets
            .Where(x => x.ManagedBet.SportEvent == sportEvent)
            .ToList();

        if (previewBet != null)
            eventBets.Add(previewBet);

        EventBetBalance result = new()
        {
            Bets = eventBets
        };

        foreach (NPCBet bet in eventBets)
        {
            result.TotalBetAmount += bet.BetAmount;

            if (bet.SelectedWinner == SportEventWinner.Home)
                result.HomePayout += bet.PotentialWinnings;
            else
                result.AwayPayout += bet.PotentialWinnings;
        }

        result.HomeBalance = result.TotalBetAmount - result.HomePayout;
        result.AwayBalance = result.TotalBetAmount - result.AwayPayout;

        return result;
    }
}

public class EventBetBalance
{
    public int TotalBetAmount;

    public int HomePayout;
    public int AwayPayout;

    public int HomeBalance;
    public int AwayBalance;

    public List<NPCBet> Bets = new();
}