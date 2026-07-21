using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCBetUI : MonoBehaviour
{
    [Header("Settings")]

    [SerializeField]
    private GameObject requestedHeader;

    [SerializeField]
    private GameObject placedHeader;

    [SerializeField]
    private GameObject pendingPaymentHeader;

    [SerializeField]
    private GameObject resultsContent;

    [SerializeField]
    private GameObject acceptLayout;

    [Header("Play Day")]

    [SerializeField]
    private TextMeshProUGUI playDayText;

    [SerializeField]
    private TextMeshProUGUI playHourText;

    [Header("Home Team")]

    [SerializeField]
    private Image homeTeamBadge;

    [Header("Away Team")]

    [SerializeField]
    private Image awayTeamBadge;

    [Header("Placed Bet")]

    [SerializeField]
    private TextMeshProUGUI placedTeamText;

    [SerializeField]
    private Image placedTeamBadge;

    [SerializeField]
    private TextMeshProUGUI placedOddsText;

    [SerializeField]
    private TextMeshProUGUI placedAmountText;

    [SerializeField]
    private TextMeshProUGUI placedOddsMultiplier;

    [SerializeField]
    private TextMeshProUGUI potentialEarningsText;

    private float requestWidth = 1500f;

    private float placedWidth = 800f;

    private RectTransform rectTransform;

    private void Awake()
    {
        gameObject.SetActive(false);
        rectTransform = GetComponent<RectTransform>();
    }

    public void SetRequestedUI()
    {
        rectTransform.sizeDelta = new Vector2(requestWidth, rectTransform.sizeDelta.y);

        requestedHeader.SetActive(true);
        placedHeader.SetActive(false);
        pendingPaymentHeader.SetActive(false);

        resultsContent.SetActive(true);
        acceptLayout.SetActive(true);
    }

    public void SetPlacedUI()
    {
        rectTransform.sizeDelta = new Vector2(placedWidth, rectTransform.sizeDelta.y);

        requestedHeader.SetActive(false);
        placedHeader.SetActive(true);
        pendingPaymentHeader.SetActive(false);

        resultsContent.SetActive(false);
        acceptLayout.SetActive(false);
    }

    public void SetPendingPaymentUI()
    {
        rectTransform.sizeDelta = new Vector2(placedWidth, rectTransform.sizeDelta.y);

        requestedHeader.SetActive(false);
        placedHeader.SetActive(false);
        pendingPaymentHeader.SetActive(true);

        resultsContent.SetActive(false);
        acceptLayout.SetActive(false);
    }

    public void SetPlayDayText(string playDay)
    {
        playDayText.text = playDay;
    }

    public void SetPlayHourText(string playHour)
    {
        playHourText.text = playHour;
    }

    public void SetHomeTeamBadge(Sprite homeBadge)
    {
        homeTeamBadge.sprite = homeBadge;
    }

    public void SetAwayTeamBadge(Sprite awayBadge)
    {
        awayTeamBadge.sprite = awayBadge;
    }

    public void SetPlacedTeamText(string placedTeam)
    {
        placedTeamText.text = placedTeam;
    }

    public void SetPlacedBadge(Sprite placedBadge)
    {
        placedTeamBadge.sprite = placedBadge;
    }

    public void SetPlacedOdds(string placedOdds)
    {
        placedOddsText.text = placedOdds;
        placedOddsMultiplier.text = $"x {placedOdds}";
    }

    public void SetPlacedAmount(string placedAmount)
    {
        placedAmountText.text = $"{placedAmount} $";
    }

    public void SetPotentialEarningsText(string potentialEarnings)
    {
        potentialEarningsText.text = $"{potentialEarnings} $";
    }
}
