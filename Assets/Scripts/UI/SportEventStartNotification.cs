using RainbowArt.CleanFlatUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SportEventStartNotification : MonoBehaviour
{
    [SerializeField]
    private Notification notification;

    [SerializeField]
    private TextMeshProUGUI homeTeamName;

    [SerializeField]
    private TextMeshProUGUI awayTeamName;

    [SerializeField]
    private Image homeTeamBadge;

    [SerializeField]
    private Image awayTeamBadge;

    private void OnEnable()
    {
        SportsEventsManager.Instance.OnSportEventStarted += ShowNotification;
    }

    private void OnDisable()
    {
        SportsEventsManager.Instance.OnSportEventStarted -= ShowNotification;
    }

    private void ShowNotification(SportEventData sportEvent)
    {
        LoadContent(sportEvent);

        notification.ShowNotification();
    }

    private void LoadContent(SportEventData sportEvent)
    {
        homeTeamName.text = sportEvent.HomeTeam.TeamName;
        awayTeamName.text = sportEvent.AwayTeam.TeamName;

        homeTeamBadge.sprite = sportEvent.HomeTeam.TeamBadge;
        awayTeamBadge.sprite = sportEvent.AwayTeam.TeamBadge;
    }
}
