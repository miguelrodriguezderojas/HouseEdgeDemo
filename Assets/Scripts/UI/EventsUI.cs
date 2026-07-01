using TMPro;
using UnityEngine;

public class EventsUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI eventsText;

    private void OnEnable()
    {
        TimeManager.Instance.OnNewDay += UpdateSportsEventsUI;
        SportsEventsManager.Instance.OnNewSportEventCreation += UpdateSportsEventsUI;
    }

    private void OnDisable()
    {
        TimeManager.Instance.OnNewDay += UpdateSportsEventsUI;
        SportsEventsManager.Instance.OnNewSportEventCreation -= UpdateSportsEventsUI;
    }

    private void UpdateSportsEventsUI()
    {
        if (eventsText != null)
        {
            eventsText.text = SportsEventsManager.Instance.GetUpcomingEvents();
        }
    }
}
