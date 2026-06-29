using UnityEngine;

public class SportEventFactory
{
    private readonly SportEventPavilionRegistry registry;

    public SportEventFactory(
        SportEventPavilionRegistry registry)
    {
        this.registry = registry;
    }

    public SportEventData Create(
        int day,
        int hour,
        SportEventType type,
        SportEventTier tier,
        TeamState home,
        TeamState away,
        MatchOdds odds)
    {
        var pavilions = registry.GetPavilions(type, tier);

        if (pavilions.Count == 0)
        {
            Debug.LogWarning("No pavilion found.");
            return null;
        }

        return new SportEventData()
        {
            Day = day,
            Hour = hour,
            Type = type,
            Tier = tier,
            Pavilion = pavilions[0],
            homeTeam = home,
            awayTeam = away,
            matchOdds = odds
        };
    }
}