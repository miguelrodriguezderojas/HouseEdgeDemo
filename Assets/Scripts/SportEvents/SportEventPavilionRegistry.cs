using System;
using System.Collections.Generic;

public class SportEventPavilionRegistry
{
    private readonly Dictionary<(SportEventType, SportEventTier), List<SportEventPavilionState>> pavilions = new();

    public void Register(SportEventPavilionState pavilion)
    {
        var key = (pavilion.Type, pavilion.Tier);

        if (!pavilions.TryGetValue(key, out var list))
        {
            list = new();
            pavilions.Add(key, list);
        }

        list.Add(pavilion);
    }

    public IReadOnlyList<SportEventPavilionState> GetPavilions(SportEventType type, SportEventTier tier)
    {
        if (pavilions.TryGetValue((type, tier), out var list))
            return list;

        return Array.Empty<SportEventPavilionState>();
    }
}