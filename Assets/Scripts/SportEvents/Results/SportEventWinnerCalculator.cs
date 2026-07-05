using UnityEngine;

public class SportEventWinnerCalculator
{
    public SportEventWinner CalculateEventWinner(SportEventData eventData)
    {
        return GenerateWinner(eventData.MatchOdds);
    }

    private SportEventWinner GenerateWinner(MatchOdds odds)
    {
        float randomValue = UnityEngine.Random.value;

        if (randomValue < odds.HomeWinProbability)
            return SportEventWinner.Home;

        randomValue -= odds.HomeWinProbability;

        if (randomValue < odds.DrawProbability)
            return SportEventWinner.Draw;

        return SportEventWinner.Away;
    }
}
