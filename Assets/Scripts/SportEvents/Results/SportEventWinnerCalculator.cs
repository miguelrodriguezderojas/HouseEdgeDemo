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

        return SportEventWinner.Away;
    }
}
