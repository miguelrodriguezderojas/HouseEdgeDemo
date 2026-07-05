using UnityEngine;

public class FootballResultGenerator : ISportResultGenerator
{
    public SportEventResult Generate(SportEventWinner winner,float dominance)
    {
        if (winner == SportEventWinner.Draw)
            return GenerateDraw();

        int goalDifference = GenerateGoalDifference(dominance);

        int loserGoals = GenerateLoserGoals(dominance);

        int winnerGoals = loserGoals + goalDifference;

        return CreateResult(winner, winnerGoals, loserGoals);
    }

    private int GenerateGoalDifference(float dominance)
    {
        float randomValue = Random.value;

        float oneGoalChance = Mathf.Lerp(0.75f, 0.20f, dominance);

        float twoGoalChance = Mathf.Lerp(0.20f, 0.30f, dominance);

        float threeGoalChance = Mathf.Lerp(0.04f, 0.25f, dominance);

        if (randomValue < oneGoalChance)
            return 1;

        randomValue -= oneGoalChance;

        if (randomValue < twoGoalChance)
            return 2;

        randomValue -= twoGoalChance;

        if (randomValue < threeGoalChance)
            return 3;

        return Random.Range(4, 7);
    }

    private int GenerateLoserGoals(float dominance)
    {
        float scoreChance = Mathf.Lerp(0.65f, 0.20f, dominance);

        if (Random.value > scoreChance)
            return 0;

        return Random.value < 0.8f
            ? 1
            : 2;
    }

    private SportEventResult GenerateDraw()
    {
        float randomValue = Random.value;

        int goals = randomValue switch
        {
            < 0.25f => 0,
            < 0.70f => 1,
            < 0.95f => 2,
            _ => 3
        };

        return new SportEventResult
        {
            HomeResult = goals,
            AwayResult = goals,
            Winner = SportEventWinner.Draw
        };
    }

    private SportEventResult CreateResult(SportEventWinner winner, int winnerGoals, int loserGoals)
    {
        return winner == SportEventWinner.Home
            ? new SportEventResult
            {
                HomeResult = winnerGoals,
                AwayResult = loserGoals,
                Winner = winner
            }
            : new SportEventResult
            {
                HomeResult = loserGoals,
                AwayResult = winnerGoals,
                Winner = winner
            };
    }
}