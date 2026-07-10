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
            Debug.Log("No available bets.");
            return;
        }

        ManagedBet selectedBet = npcBetSelector.SelectBet(npcBetting, ManagedBets);

        if (selectedBet == null)
        {
            Debug.Log("NPC rejected all bets.");
            return;
        }

        NPCBet npcBet = CreateNPCBet(npcBetting,selectedBet);

        npcBetting.PlaceBet(npcBet);

        activeBets.Add(npcBet);
    }

    private NPCBet CreateNPCBet(NPCBettingController npcBetting,ManagedBet managedBet)
    {
        SportEventWinner selectedWinner = SelectWinner(managedBet);

        float amount = CalculateBetAmount(npcBetting);

        float odds = managedBet.GetOdds(selectedWinner);

        return new NPCBet(
            npcBetting.npc,
            managedBet,
            selectedWinner,
            amount,
            odds);
    }

    private SportEventWinner SelectWinner(ManagedBet managedBet)
    {
        return SportEventWinner.Home;
    }

    private float CalculateBetAmount(NPCBettingController npcBetting)
    {
        return 1f;
    }

    public void PayNPC(NPCBettingController controller)
    {

    }

}