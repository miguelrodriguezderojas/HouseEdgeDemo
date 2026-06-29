using UnityEngine;

[CreateAssetMenu(
    menuName = "House Edge/Pavilion Definition",
    fileName = "Pavilion Definition")]
public class SportEventPavilionDefinition : ScriptableObject
{
    public int Id;

    public string Name;

    public SportEventType Type;

    public SportEventTier Tier;

    public int Capacity;

    public SportEventPavilionState CreateData()
    {
        return new SportEventPavilionState()
        {
            Id = Id,
            Name = Name,
            Type = Type,
            Tier = Tier,
            Capacity = Capacity
        };
    }
}