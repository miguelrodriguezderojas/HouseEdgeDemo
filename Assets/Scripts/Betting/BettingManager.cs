using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BettingManager : MonoBehaviour, IGameSystem
{
    public static BettingManager Instance;

    private readonly List<ManagedBet> managedEvents = new();

    public IReadOnlyList<ManagedBet> ManagedEvents => managedEvents;

    public event Action OnNewBetManaged;

    public int baseBetInterest = 30;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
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

        managedEvents.Add(managedEvent);
        OnNewBetManaged?.Invoke();

        return managedEvent;
    }

    public bool IsManagingBet(SportEventData sportEvent)
    {
        return managedEvents.Any(x => x.SportEvent == sportEvent);
    }

    public string GetManagedBetsDebugString()
    {
        if (managedEvents.Count == 0)
            return "No managed bets.";

        return string.Join(
            "\n",
            managedEvents.Select(bet =>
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

    public void BuyAdvertising()
    {
        baseBetInterest += 10;
    }

    public void RejectBet()
    {
        baseBetInterest -= 5;
    }
}