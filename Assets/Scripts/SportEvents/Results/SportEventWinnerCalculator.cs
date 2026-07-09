using UnityEngine;

public class SportEventWinnerCalculator
{
    public SportEventWinner CalculateEventWinner(SportEventData eventData)
    {
        return GenerateWinner(eventData.MatchProbabilities);
    }

    private SportEventWinner GenerateWinner(MatchProbabilities odds)
    {
        float randomValue = UnityEngine.Random.value;

        if (randomValue < odds.HomeWinProbability)
            return SportEventWinner.Home;

        return SportEventWinner.Away;
    }
}
