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

        // Redondear a dos decimales
        homeWinProbability = Mathf.Round(homeWinProbability * 100f) / 100f;

        // Asegurar que ambas suman exactamente 1.00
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
