using UnityEngine;

public class MatchOddsCalculator
{
    SportsEventsConfig config;

    public MatchOddsCalculator(SportsEventsConfig config)
    {
        this.config = config;
    }

    public MatchOdds Calculate(TeamState home, TeamState away, bool allowsDraws)
    {
        int difference = (home.CurrentStrength + config.HomeAdvantage) - away.CurrentStrength;

        float homeWin = 1f / (1f + Mathf.Exp(-difference / config.StrengthScale));

        // Solo aplicamos probabilidades al empate si se permiten empates
        float draw = 0f;
        if (allowsDraws)
        {
            draw = config.BaseDrawProbability;
        }

        // Cuanto mayor sea la diferencia de nivel, menos probable es el empate
        draw *= Mathf.Exp(-Mathf.Abs(difference) / config.DrawFalloff);

        // Repartimos el resto entre victoria local y visitante
        float remaining = 1f - draw;

        return new MatchOdds(homeWin * remaining, (1f - homeWin) * remaining);
    }
}

public class MatchOdds
{
    public float HomeWinProbability;
    public float AwayWinProbability;

    public MatchOdds(float homeWinProbability, float awayWinProbability)
    {
        HomeWinProbability = homeWinProbability;
        AwayWinProbability = awayWinProbability;
    }

    public MatchOdds(MatchOdds other)
    {
        HomeWinProbability = other.HomeWinProbability;
        AwayWinProbability = other.AwayWinProbability;
    }
}
