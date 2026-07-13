using UnityEngine;

[CreateAssetMenu(fileName = "TeamDefinition", menuName = "House Edge/Sports Events/Team Definition")]
public class TeamDefinition : ScriptableObject
{
    public string TeamName;

    public SportEventType Sport;

    public SportEventTier Tier;

    public int BaseStrength;

    public SportsVenueState Venue;

    public Sprite teamBadge;
}
