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
    private GameObject rejectedBetsHeader;

    [SerializeField]
    private GameObject contentLayout;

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

    [Header("Results Balances")]

    [SerializeField]
    private Image result1_homeBadge;

    [SerializeField]
    private Image result1_awayBadge;

    [SerializeField]
    private TextMeshProUGUI result1_balanceResult;

    [SerializeField]
    private Image result2_homeBadge;

    [SerializeField]
    private Image result2_awayBadge;

    [SerializeField]
    private TextMeshProUGUI result2_balanceResult;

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

        DeactivateHeaders();
        requestedHeader.SetActive(true);

        resultsContent.SetActive(true);
        contentLayout.SetActive(true);
        acceptLayout.SetActive(true);
    }

    public void SetPlacedUI()
    {
        rectTransform.sizeDelta = new Vector2(placedWidth, rectTransform.sizeDelta.y);

        DeactivateHeaders();
        placedHeader.SetActive(true);

        resultsContent.SetActive(false);
        contentLayout.SetActive(true);
        acceptLayout.SetActive(false);
    }

    public void SetPendingPaymentUI()
    {
        rectTransform.sizeDelta = new Vector2(placedWidth, rectTransform.sizeDelta.y);

        DeactivateHeaders();
        pendingPaymentHeader.SetActive(true);

        resultsContent.SetActive(false);
        contentLayout.SetActive(true);
        acceptLayout.SetActive(false);
    }

    public void SetBetsRejectedUI()
    {
        rectTransform.sizeDelta = new Vector2(placedWidth, rectTransform.sizeDelta.y);

        DeactivateHeaders();
        rejectedBetsHeader.SetActive(true);

        contentLayout.SetActive(false);
        acceptLayout.SetActive(false);
    }

    private void DeactivateHeaders()
    {
        requestedHeader.SetActive(false);
        placedHeader.SetActive(false);
        pendingPaymentHeader.SetActive(false);
        rejectedBetsHeader.SetActive(false);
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

        result1_homeBadge.sprite = homeBadge;
        result2_homeBadge.sprite = homeBadge;
    }

    public void SetAwayTeamBadge(Sprite awayBadge)
    {
        awayTeamBadge.sprite = awayBadge;

        result1_awayBadge.sprite = awayBadge;
        result2_awayBadge.sprite = awayBadge;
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

    public void SetHomeWinBalance(string homeWinBalance)
    {
        result1_balanceResult.text = $"{homeWinBalance} $";
    }

    public void SetAwayWinBalance(string awayWinBalance)
    {
        result2_balanceResult.text = $"{awayWinBalance} $";
    }
}
