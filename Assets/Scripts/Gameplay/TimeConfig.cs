using UnityEngine;

[CreateAssetMenu(fileName = "TimeConfig", menuName = "House Edge/Time/Time Config")]
public class TimeConfig : ScriptableObject
{
    public float dayDurationInMinutes = 20;

    public int morningStartHour = 8;
    public int nightStartHour = 21;
}
