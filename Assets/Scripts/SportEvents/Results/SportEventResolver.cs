using System;
using UnityEngine;

public class SportEventResolver
{
    private SportEventWinnerCalculator winnerCalculator = new SportEventWinnerCalculator();

    private SportEventResultCalculator resultCalculator = new SportEventResultCalculator();

    public void Initialize()
    {
        resultCalculator.Initialize();
    }

    public SportEventResult Resolve(SportEventData sportEvent)
    {
        SportEventWinner winner = winnerCalculator.CalculateEventWinner(sportEvent);

        SportEventResult result = resultCalculator.CalculateEventResult(sportEvent, winner);

        return result;
    }
}
