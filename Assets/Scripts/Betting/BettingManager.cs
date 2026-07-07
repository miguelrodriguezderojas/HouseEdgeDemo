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

    public void StartManagingBet(SportEventData sportEvent)
    {
        if (IsManagingBet(sportEvent))
            return;

        ManagedBet managedEvent = new(sportEvent);

        managedEvents.Add(managedEvent);
        OnNewBetManaged?.Invoke();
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
                SportEventData sportEvent = bet.SportEvent;

                return
                    $"{sportEvent.HomeTeam.TeamName} vs {sportEvent.AwayTeam.TeamName} | " +
                    $"Day: {sportEvent.Day} {sportEvent.Hour}:00 | " +
                    $"Odds: Home-{sportEvent.MatchOdds.HomeWinProbability * 100f:F1}% Away-{sportEvent.MatchOdds.AwayWinProbability * 100f:F1}% Draw-{sportEvent.MatchOdds.DrawProbability * 100f:F1}% | " +
                    $"State: {bet.State}";
            })
        );
    }
}