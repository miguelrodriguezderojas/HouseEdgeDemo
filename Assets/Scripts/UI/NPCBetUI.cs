using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCBetUI : MonoBehaviour
{
    [Header("Play Day")]

    [SerializeField]
    private TextMeshProUGUI playDayText;

    [SerializeField]
    private TextMeshProUGUI playHourText;

    [Header("Home Team")]

    [SerializeField]
    private TextMeshProUGUI homeTeamNameText;

    [SerializeField]
    private Image homeTeamBadge;

    [Header("Away Team")]

    [SerializeField]
    private TextMeshProUGUI awayTeamNameText;

    [SerializeField]
    private Image awayTeamBadge;

    [Header("Placed Bet")]

    [SerializeField]
    private Image placedTeamBadge;

    [SerializeField]
    private TextMeshProUGUI placedOddsText;

    [SerializeField]
    private TextMeshProUGUI placedAmountText;

    [SerializeField]
    private TextMeshProUGUI potentialEarningsText;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void SetPlayDayText(string playDay)
    {
        playDayText.text = playDay;
    }

    public void SetPlayHourText(string playHour)
    {
        playHourText.text = playHour;
    }

    public void SetHomeTeamText(string homeName)
    {
        homeTeamNameText.text = homeName;
    }

    public void SetHomeTeamBadge(Sprite homeBadge)
    {
        homeTeamBadge.sprite = homeBadge;
    }

    public void SetAwayTeamText(string awayName)
    {
        awayTeamNameText.text = awayName;
    }

    public void SetAwayTeamBadge(Sprite awayBadge)
    {
        awayTeamBadge.sprite = awayBadge;
    }

    public void SetPlacedBadge(Sprite placedBadge)
    {
        placedTeamBadge.sprite = placedBadge;
    }

    public void SetPlacedOdds(string placedOdds)
    {
        placedOddsText.text = placedOdds;
    }

    public void SetPlacedAmount(string placedAmount)
    {
        placedAmountText.text = placedAmount;
    }

    public void SetPotentialEarningsText(string potentialEarnings)
    {
        potentialEarningsText.text = potentialEarnings;
    }
}
