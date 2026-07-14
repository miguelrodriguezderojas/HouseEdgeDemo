using System.Collections.Generic;
using UnityEngine;

public class TeamState
{
    public TeamDefinition Definition { get; }

    public string TeamName => Definition.TeamName;

    public Sprite TeamBadge => Definition.teamBadge;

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

    public float GetStars()
    {
        if (currentStrength < 100) return 0.5f;
        if (currentStrength < 200) return 1f;
        if (currentStrength < 300) return 1.5f;
        if (CurrentStrength < 400) return 2f;
        if (currentStrength < 500) return 2.5f;
        if (CurrentStrength < 600) return 3f;
        if (currentStrength < 700) return 3.5f;
        if (CurrentStrength < 800) return 4f;
        if (currentStrength < 900) return 4.5f;

        return 5f;
    }
}
