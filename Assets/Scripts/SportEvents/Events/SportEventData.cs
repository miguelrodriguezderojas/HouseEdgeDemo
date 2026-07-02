public class SportEventData
{
    public int Day;

    public int Hour;

    public SportEventType Type;

    public SportEventTier Tier;

    public SportsVenueState Pavilion;

    public TeamState homeTeam;

    public TeamState awayTeam;

    public MatchOdds matchOdds;

    public LeagueState league;

    public SportEventResult result = new();
}

public class SportEventResult
{
    public int homeResult = 2;

    public int awayResult = 1;

    public SportEventWinner winner = SportEventWinner.Home;
}

public enum SportEventWinner
{
    Home,
    Away,
    Draw
}