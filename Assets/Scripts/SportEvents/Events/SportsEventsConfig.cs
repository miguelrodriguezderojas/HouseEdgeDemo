using UnityEngine;

[CreateAssetMenu(
    fileName = "Odds Config",
    menuName = "House Edge/Sports Events/Odds Config")]
public class SportsEventsConfig : ScriptableObject
{
    [Header("Strength")]
    [Min(1)]
    public float StrengthScale = 150f;

    [Header("Draw Probability")]
    [Range(0f, 1f)]
    public float BaseDrawProbability = 0.20f;

    [Min(1)]
    public float DrawFalloff = 300f;

    [Header("Home Advantage")]
    public int HomeAdvantage = 25;
}