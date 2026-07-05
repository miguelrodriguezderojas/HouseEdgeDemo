using UnityEngine;

[CreateAssetMenu(fileName = "League", menuName = "House Edge/Sports Events/League")]
public class LeagueDefinition : ScriptableObject
{
    public string leagueName;

    public SportEventType sport;
    public SportEventTier tier;

    public int teamCount = 10;

    public int matchesPerDay = 5;

    public int roundRobbins = 2;

    public bool allowsDraws = true;

    public WeekDay[] playDays;
}