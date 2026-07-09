using UnityEngine;

public class MatchProbabilitiesCalculator
{
    SportsEventsConfig config;

    public MatchProbabilitiesCalculator(SportsEventsConfig config)
    {
        this.config = config;
    }

    public MatchProbabilities Calculate(TeamState home, TeamState away)
    {
        int difference = (home.CurrentStrength + config.HomeAdvantage) - away.CurrentStrength;

        float homeWinProbability = 1f / (1f + Mathf.Exp(-difference / config.StrengthScale));

        homeWinProbability = Mathf.Round(homeWinProbability * 1000f) / 1000f;

        float awayWinProbability = 1f - homeWinProbability;

        return new MatchProbabilities(
            homeWinProbability,
            awayWinProbability
        );
    }
}

public class MatchProbabilities
{
    public float HomeWinProbability;
    public float AwayWinProbability;

    public MatchProbabilities(float homeWinProbability, float awayWinProbability)
    {
        HomeWinProbability = homeWinProbability;
        AwayWinProbability = awayWinProbability;
    }

    public MatchProbabilities(MatchProbabilities other)
    {
        HomeWinProbability = other.HomeWinProbability;
        AwayWinProbability = other.AwayWinProbability;
    }
}
