public class SportEventData
{
    public int Day;

    public int Hour;

    public SportEventType Type;

    public SportEventTier Tier;

    public int Duration;

    public SportsVenueState Pavilion;

    public TeamState HomeTeam;

    public TeamState AwayTeam;

    public MatchProbabilities MatchProbabilities;

    public LeagueState League;

    public SportEventResult Result;

    public bool alreadyStarted = false;

    public bool HasAlreadyEnd()
    {
        int currentAbsoluteHour = GameCalendarUtility.GetAbsoluteHour(TimeManager.Instance.GetCurrentDay(), TimeManager.Instance.GetCurrentHour());

        int endAbsoluteHour = GameCalendarUtility.GetAbsoluteHour(Day, Hour + Duration);

        return currentAbsoluteHour >= endAbsoluteHour;
    }
}

public class SportEventResult
{
    public int HomeResult;

    public int AwayResult;

    public SportEventWinner Winner;
}

public enum SportEventWinner
{
    Home,
    Away
}