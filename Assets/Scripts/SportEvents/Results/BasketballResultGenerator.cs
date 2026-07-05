using UnityEngine;

public class BasketballResultGenerator : ISportResultGenerator
{
    public SportEventResult Generate(SportEventWinner winner, float dominance)
    {
        int loserScore = Random.Range(70, 101);

        int scoreDifference = GenerateScoreDifference(dominance);

        int winnerScore = loserScore + scoreDifference;

        return winner == SportEventWinner.Home
            ? new SportEventResult
            {
                HomeResult = winnerScore,
                AwayResult = loserScore,
                Winner = winner
            }
            : new SportEventResult
            {
                HomeResult = loserScore,
                AwayResult = winnerScore,
                Winner = winner
            };
    }

    private int GenerateScoreDifference(float dominance)
    {
        float randomValue = Random.value;

        float closeGameChance = Mathf.Lerp(0.70f, 0.10f, dominance);

        float mediumDifferenceChance = Mathf.Lerp(0.25f, 0.40f, dominance);

        if (randomValue < closeGameChance)
        {
            return Random.Range(1, 6);
        }

        randomValue -= closeGameChance;

        if (randomValue < mediumDifferenceChance)
        {
            return Random.Range(6, 16);
        }

        return Random.Range(16, 41);
    }
}