using System.Collections.Generic;
using UnityEngine;

public class TeamState
{
    public TeamDefinition Definition { get; }

    public string TeamName => Definition.TeamName;

    public SportEventType Sport => Definition.Sport;

    public SportEventTier Tier => Definition.Tier;

    public int BaseStrength => Definition.BaseStrength;

    private int currentStrength;

    public int CurrentStrength => currentStrength;

    private readonly List<SportEventData> eventParticipations = new();

    public TeamState(TeamDefinition definition)
    {
        Definition = definition;
        currentStrength = definition.BaseStrength;
    }

    public void AddEventParticipation(SportEventData sportEvent)
    {
        eventParticipations.Add(sportEvent);
    }

    public int GetStars()
    {
        if (currentStrength < 200) return 1;
        if (CurrentStrength < 400) return 2;
        if (CurrentStrength < 600) return 3;
        if (CurrentStrength < 800) return 4;

        return 5;
    }
}
