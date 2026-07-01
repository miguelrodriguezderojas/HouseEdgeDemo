using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeagueManager
{
    private List<LeagueState> leagues = new List<LeagueState>();

    public List<LeagueState> Leagues => leagues;

    public void Initialize(LeaguesDatabase leaguesDatabase, TeamsPool teamsPool)
    {
        foreach(LeagueDefinition league in leaguesDatabase.Leagues)
        {
            List<TeamState> leagueTeams = teamsPool.GetTeams(league.sport, league.tier);

            RegisterLeague(league, leagueTeams);
        }
    }

    private void RegisterLeague(LeagueDefinition league, List<TeamState> leagueTeams)
    {
        if(leagueTeams == null || leagueTeams.Count <= 0)
            return;

        LeagueSchedule leagueSchedule = GenerateLeagueSchedule(leagueTeams, league.roundRobbins);

        LeagueState leagueState = new LeagueState()
        {
            Definition = league,
            Teams = leagueTeams,
            Schedule = leagueSchedule,
            CurrentMatchday = 1
        };

        leagues.Add(leagueState);
    }

    private LeagueSchedule GenerateLeagueSchedule(List<TeamState> leagueTeams, int roundRobbins)
    {
        LeagueSchedule schedule = new();

        List<TeamState> teams = new(leagueTeams);

        // Si hay un número impar de equipos añadimos un BYE.
        if (teams.Count % 2 != 0)
            teams.Add(null);

        int teamCount = teams.Count;
        int roundsPerRobin = teamCount - 1;
        int matchesPerRound = teamCount / 2;

        for (int robin = 0; robin < roundRobbins; robin++)
        {
            List<TeamState> rotation = new(teams);

            for (int round = 0; round < roundsPerRobin; round++)
            {
                int matchdayNumber = robin * roundsPerRobin + round + 1;

                LeagueMatchday matchday = new(matchdayNumber);

                for (int match = 0; match < matchesPerRound; match++)
                {
                    TeamState home = rotation[match];
                    TeamState away = rotation[teamCount - 1 - match];

                    if (home == null || away == null)
                        continue;

                    // Alterna el partido del equipo fijo para equilibrar los locales.
                    if (match == 0 && round % 2 == 1)
                        (home, away) = (away, home);

                    // Cada nueva vuelta invierte todos los campos.
                    if (robin % 2 == 1)
                        (home, away) = (away, home);

                    matchday.Matches.Add(new MatchFixture(home, away));
                }

                schedule.Matchdays.Add(matchday);

                RotateTeams(rotation);
            }
        }

        return schedule;
    }

    private void RotateTeams(List<TeamState> teams)
    {
        TeamState last = teams[^1];

        teams.RemoveAt(teams.Count - 1);

        teams.Insert(1, last);
    }

}

public class LeagueState
{
    public LeagueDefinition Definition;

    public List<TeamState> Teams = new();

    public LeagueSchedule Schedule;

    public int CurrentMatchday;

    public int NextSchedulingDay = 1;
}