using RainbowArt.CleanFlatUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BlackboardColumn : MonoBehaviour
{
    private Blackboard blackboard;

    [Header("Play Day")]

    [SerializeField]
    private TextMeshProUGUI playDay;

    [SerializeField]
    private TextMeshProUGUI playHour;

    [Header("Home Team")]

    [SerializeField]
    private TextMeshProUGUI homeTeamText;

    [SerializeField]
    private Image homeTeamBadge;

    [SerializeField]
    private TeamStarsDisplay homeStarsDisplay;

    [Header("Away Team")]

    [SerializeField]
    private TextMeshProUGUI awayTeamText;

    [SerializeField]
    private Image awayTeamBadge;

    [SerializeField]
    private TeamStarsDisplay awayStarsDisplay;

    [Header("Odds")]

    [SerializeField]
    private TextMeshProUGUI homeTeamOdds;

    [SerializeField]
    private TextMeshProUGUI awayTeamOdds;

    [Header("Winning Chances")]

    [SerializeField]
    private TextMeshProUGUI homeTeamWinngingChances;

    [SerializeField]
    private TextMeshProUGUI awayTeamWinngingChances;

    [SerializeField]
    private WorldSlider expectedWinSlider;

    [Header("Risk")]

    [SerializeField]
    private TextMeshProUGUI riskText;

    [SerializeField]
    private WorldSlider riskSlider;

    [Header("Public Interest")]

    [SerializeField]
    private TextMeshProUGUI publicInterestText;

    [SerializeField]
    private ProgressBar publicInterestProgressBar;

    [SerializeField]
    private InteractionGraphicsDisabler publicInterestGraphicsDisabler;

    [Header("Clear Button")]

    [SerializeField]
    private Button clearButton;

    [Header("Highlight")]

    [SerializeField]
    private Image highlightImage;

    private ManagedBet columnBet;

    [Header("Settings")]

    [SerializeField]
    private Sprite badgePlaceholder;

    private void Awake()
    {
        ClearPlayDay();
        ClearTeamsInfo();
        ClearOdds();
        ClearWinningChances();
        ClearRiskLevel();
        ClearPublicInterest();

        clearButton.enabled = false;
    }

    private void OnEnable()
    {
        riskSlider.OnValueChanged += UpdateBetRiskLevel;
        expectedWinSlider.OnValueChanged += UpdateExpectedWinChance;
        clearButton.onClick.AddListener(ClearColumnBet);
    }

    private void OnDisable()
    {
        riskSlider.OnValueChanged -= UpdateBetRiskLevel;
        expectedWinSlider.OnValueChanged -= UpdateExpectedWinChance;
        clearButton.onClick.RemoveListener(ClearColumnBet);
    }

    public void SetBlackboard(Blackboard blackboard)
    {
        this.blackboard = blackboard;
    }

    public bool IsAvailable()
    {
        return columnBet == null;
    }

    public void PlaceCutout(ArticleCutout cutout)
    {
        if (columnBet != null)
            return;

        SportEventData sportEvent = cutout.GetArticle().RelatedEvent;
        if (sportEvent == null)
            return;

        if (sportEvent.HasAlreadyEnd())
            return;

        DeactivateHighlight();

        blackboard.StartManagingBet(this, sportEvent);

        Destroy(cutout.gameObject);
    }

    public void ActivateHighlight()
    {
        if (highlightImage.enabled == true)
            return;

        if (!IsAvailable())
            return;

        highlightImage.enabled = true;
    }

    public void DeactivateHighlight()
    {
        if (highlightImage.enabled == false)
            return;

        highlightImage.enabled = false;
    }

    public void SetColumnBet(ManagedBet bet)
    {
        columnBet = bet;

        LoadPlayDay();

        LoadTeamsInfo();

        LoadOdds();

        LoadWinningChances();

        LoadRiskLevel();

        LoadPublicInterest();

        riskSlider.EnableSlider();
        expectedWinSlider.EnableSlider();
        publicInterestGraphicsDisabler.EnableGraphics();
        clearButton.enabled = true;

        bet.OnManagedBetClosed += ClearColumnBet;
    }

    private void ClearColumnBet()
    {
        columnBet.OnManagedBetClosed -= ClearColumnBet;

        columnBet.CloseManagedBet();
        columnBet = null;

        ClearPlayDay();
        ClearTeamsInfo();
        ClearOdds();
        ClearWinningChances();
        ClearRiskLevel();
        ClearPublicInterest();

        clearButton.enabled = false;

        blackboard.StopManagingBet();
    }

    private void LoadPlayDay()
    {
        playDay.text = columnBet.SportEvent.Day.ToString();
        playHour.text = GameCalendarUtility.GetFormattedHour(columnBet.SportEvent.Hour);
    }

    private void ClearPlayDay()
    {
        playDay.text = "-";
        playHour.text = "-";
    }

    private void LoadTeamsInfo()
    {
        homeTeamText.text = columnBet.SportEvent.HomeTeam.TeamName;
        homeTeamBadge.sprite = columnBet.SportEvent.HomeTeam.TeamBadge;
        homeTeamBadge.preserveAspect = true;
        homeStarsDisplay.RenderStars(columnBet.SportEvent.HomeTeam.GetStars());

        awayTeamText.text = columnBet.SportEvent.AwayTeam.TeamName;
        awayTeamBadge.sprite = columnBet.SportEvent.AwayTeam.TeamBadge;
        awayTeamBadge.preserveAspect = true;
        awayStarsDisplay.RenderStars(columnBet.SportEvent.AwayTeam.GetStars());
    }

    private void ClearTeamsInfo()
    {
        homeTeamText.text = "---";
        homeTeamBadge.sprite = badgePlaceholder;
        homeTeamBadge.preserveAspect = true;
        homeStarsDisplay.RenderStars(0);

        awayTeamText.text = "---";
        awayTeamBadge.sprite = badgePlaceholder;
        awayTeamBadge.preserveAspect = true;
        awayStarsDisplay.RenderStars(0);
    }

    private void LoadOdds()
    {
        homeTeamOdds.text = columnBet.HomeOfferedOdds.ToString();

        awayTeamOdds.text = columnBet.AwayOfferedOdds.ToString();
    }

    private void ClearOdds()
    {
        homeTeamOdds.text = "--";

        awayTeamOdds.text = "--";
    }

    private void LoadWinningChances()
    {
        string homeChances = $"{columnBet.ExpectedProbabilities.HomeWinProbability * 100f} %";
        homeTeamWinngingChances.text = homeChances;

        //string awayChances = $"{(1f - columnBet.ExpectedProbabilities.HomeWinProbability) * 100f} %";
        string awayChances = $"{columnBet.ExpectedProbabilities.AwayWinProbability * 100f} %";
        awayTeamWinngingChances.text = awayChances;

        expectedWinSlider.SetSliderValue(columnBet.ExpectedProbabilities.HomeWinProbability * 100f);
    }

    private void ClearWinningChances()
    {
        homeTeamWinngingChances.text = "-";

        awayTeamWinngingChances.text = "-";

        expectedWinSlider.SetSliderValue(50f);
        expectedWinSlider.DisableSlider();
    }

    private void LoadRiskLevel()
    {
        riskText.text = RiskLevelUtility.GetRiskLevelText(columnBet.RiskLevel);

        riskSlider.SetSliderValue(columnBet.RiskLevel);
    }

    private void ClearRiskLevel()
    {
        riskText.text = "---";

        riskSlider.SetSliderValue(0);
        riskSlider.DisableSlider();
    }

    private void LoadPublicInterest()
    {
        string publicInterest = $"{columnBet.PublicInterest} %";
        publicInterestText.text = publicInterest;

        publicInterestProgressBar.CurrentValue = columnBet.PublicInterest;
    }

    private void ClearPublicInterest()
    {
        publicInterestText.text = "-";

        publicInterestProgressBar.CurrentValue = 50f;
        publicInterestGraphicsDisabler.DisableGraphics();
    }

    public void UpdateBetRiskLevel()
    {
        columnBet.SetRiskLevel((int)riskSlider.GetSliderValue());

        LoadOdds();

        LoadRiskLevel();

        LoadPublicInterest();
    }

    public void UpdateExpectedWinChance()
    {
        float homeWin = expectedWinSlider.GetSliderValue() / 100f;

        float awayWin = Mathf.Round((1f - homeWin) * 100f) / 100f;

        columnBet.SetExpectedProbabilities(homeWin, awayWin);

        LoadOdds();

        LoadWinningChances();
    }
}
