using System;
using System.Collections.Generic;
using UnityEngine;

public class TeamsPool
{
    Dictionary<(SportEventType, SportEventTier), List<TeamState>> teams = new();

    public TeamsPool(TeamsDatabase database)
    {
        foreach (var definition in database.Teams)
        {
            Register(new TeamState(definition));
        }
    }

    private void Register(TeamState state)
    {
        var key = (state.Sport, state.Tier);

        if (!teams.TryGetValue(key, out var list))
        {
            list = new();
            teams.Add(key, list);
        }

        list.Add(state);
    }

    private List<TeamState> GetTeams(SportEventType type, SportEventTier tier)
    {
        if (teams.TryGetValue((type, tier), out var list))
            return list;

        return new List<TeamState>();
    }

    public bool TryGetMatchParticipants(SportEventType type, SportEventTier tier, out TeamState home, out TeamState away)
    {
        var availableTeams = GetTeams(type, tier);

        if (availableTeams.Count < 2)
        {
            home = null;
            away = null;
            return false;
        }

        int homeIndex = UnityEngine.Random.Range(0, availableTeams.Count);

        int awayIndex;

        do
        {
            awayIndex = UnityEngine.Random.Range(0, availableTeams.Count);
        }
        while (awayIndex == homeIndex);

        home = availableTeams[homeIndex];
        away = availableTeams[awayIndex];

        return true;
    }
}
