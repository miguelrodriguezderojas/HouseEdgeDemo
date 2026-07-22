using RainbowArt.CleanFlatUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SportEventFinishNotification : MonoBehaviour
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

    [SerializeField]
    private TextMeshProUGUI homeTeamResult;

    [SerializeField]
    private TextMeshProUGUI awayTeamResult;

    private void OnEnable()
    {
        SportsEventsManager.Instance.OnSportEventResolved += ShowNotification;
    }

    private void OnDisable()
    {
        SportsEventsManager.Instance.OnSportEventResolved -= ShowNotification;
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

        homeTeamResult.text = sportEvent.Result.HomeResult.ToString();
        awayTeamResult.text = sportEvent.Result.AwayResult.ToString();
    }
}
