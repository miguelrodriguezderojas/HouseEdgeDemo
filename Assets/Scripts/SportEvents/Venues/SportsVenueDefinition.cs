using UnityEngine;

[CreateAssetMenu(
    menuName = "House Edge/Pavilion Definition",
    fileName = "Pavilion Definition")]
public class SportsVenueDefinition : ScriptableObject
{
    public int Id;

    public string Name;

    public SportEventType Type;

    public SportEventTier Tier;

    public int Capacity;

    public SportsVenueState CreateData()
    {
        return new SportsVenueState()
        {
            Id = Id,
            Name = Name,
            Type = Type,
            Tier = Tier,
            Capacity = Capacity
        };
    }
}