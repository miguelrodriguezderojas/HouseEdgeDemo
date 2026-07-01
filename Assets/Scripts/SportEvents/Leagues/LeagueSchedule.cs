using System.Collections.Generic;
using UnityEngine;

public class LeagueSchedule
{
    public List<LeagueMatchday> Matchdays { get; } = new();
}

public class LeagueMatchday
{
    public int MatchdayNumber;
    public List<MatchFixture> Matches { get; } = new();

    public LeagueMatchday(int matchdayNumber)
    {
        MatchdayNumber = matchdayNumber;
    }
}

public class MatchFixture
{
    public TeamState Home;
    public TeamState Away;

    public MatchFixture(TeamState home, TeamState away)
    {
        Home = home;
        Away = away;
    }
}
