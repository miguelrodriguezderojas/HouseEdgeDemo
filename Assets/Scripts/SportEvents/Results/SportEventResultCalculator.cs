using System;
using System.Collections.Generic;
using UnityEngine;

public class SportEventResultCalculator
{
    private float dominanceRandomVariation = 0.15f;

    private readonly Dictionary<SportEventType, ISportResultGenerator> resultGenerators = new();

    public void Initialize()
    {
        RegisterResultGenerators();
    }

    public SportEventResult CalculateEventResult(SportEventData sportEvent,SportEventWinner winner)
    {
        float dominance = CalculateDominance(sportEvent.MatchProbabilities,winner);

        return GenerateResult(sportEvent,winner,dominance);
    }

    private float CalculateDominance(MatchProbabilities matchOdds,SportEventWinner winner)
    {
        if (winner == SportEventWinner.Draw)
            return 0f;

        float winnerProbability;
        float loserProbability;

        switch (winner)
        {
            case SportEventWinner.Home:

                winnerProbability = matchOdds.HomeWinProbability;

                loserProbability = matchOdds.AwayWinProbability;

                break;

            case SportEventWinner.Away:

                winnerProbability = matchOdds.AwayWinProbability;

                loserProbability = matchOdds.HomeWinProbability;

                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(winner), winner, null);
        }

        float probabilityDifference = winnerProbability - loserProbability;

        float randomVariation = UnityEngine.Random.Range(-dominanceRandomVariation, dominanceRandomVariation);

        return Mathf.Clamp01(probabilityDifference + randomVariation);
    }

    private SportEventResult GenerateResult(SportEventData sportEvent, SportEventWinner winner, float dominance)
    {
        if (!resultGenerators.TryGetValue(sportEvent.Type,out ISportResultGenerator generator))
        {
            throw new InvalidOperationException($"No result generator registered for {sportEvent.Type}");
        }

        return generator.Generate(winner, dominance);
    }

    private void RegisterResultGenerators()
    {
        Register(SportEventType.Football,new FootballResultGenerator());

        Register(SportEventType.Basketball,new BasketballResultGenerator());
    }

    private void Register(SportEventType sportType,ISportResultGenerator generator)
    {
        resultGenerators.Add(sportType,generator);
    }
}
