using TMPro;
using UnityEngine;

public class EventsUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI eventsText;

    private void Awake()
    {
        UpdateSportsEventsUI();
    }

    private void OnEnable()
    {
        SportsEventsManager.Instance.OnNewSportEventCreation += UpdateSportsEventsUI;
    }

    private void OnDisable()
    {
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
