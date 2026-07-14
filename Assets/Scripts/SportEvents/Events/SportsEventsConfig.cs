using UnityEngine;

[CreateAssetMenu(
    fileName = "Odds Config",
    menuName = "House Edge/Sports Events/Odds Config")]
public class SportsEventsConfig : ScriptableObject
{
    [Header("Strength")]
    [Min(1)]
    public float StrengthScale = 150f;

    [Header("Home Advantage")]
    public int HomeAdvantage = 50;
}