using UnityEngine;

public class MatchOddsCalculator
{
    SportsEventsConfig config;

    public MatchOddsCalculator(SportsEventsConfig config)
    {
        this.config = config;
    }

    public MatchOdds Calculate(TeamState home, TeamState away)
    {
        int difference = (home.CurrentStrength + config.HomeAdvantage) - away.CurrentStrength;

        float homeWin = 1f / (1f + Mathf.Exp(-difference / config.StrengthScale));

        // Probabilidad base de empate
        float draw = config.BaseDrawProbability;

        // Cuanto mayor sea la diferencia de nivel, menos probable es el empate
        draw *= Mathf.Exp(-Mathf.Abs(difference) / config.DrawFalloff);

        // Repartimos el resto entre victoria local y visitante
        float remaining = 1f - draw;

        return new MatchOdds
        {
            HomeWinProbability = homeWin * remaining,
            AwayWinProbability = (1f - homeWin) * remaining,
            DrawProbability = draw
        };
    }
}

public class MatchOdds
{
    public float HomeWinProbability;
    public float DrawProbability;
    public float AwayWinProbability;
}
