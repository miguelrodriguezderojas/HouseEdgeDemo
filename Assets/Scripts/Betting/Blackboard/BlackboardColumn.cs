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

    [Header("Highlight")]

    [SerializeField]
    private Image highlightImage;

    private ManagedBet columnBet;

    private void Awake()
    {
        riskSlider.DisableSlider();
        expectedWinSlider.DisableSlider();
        publicInterestGraphicsDisabler.DisableGraphics();
    }

    private void OnEnable()
    {
        riskSlider.OnValueChanged += UpdateBetRiskLevel;
        expectedWinSlider.OnValueChanged += UpdateExpectedWinChance;
    }

    private void OnDisable()
    {
        riskSlider.OnValueChanged -= UpdateBetRiskLevel;
        expectedWinSlider.OnValueChanged -= UpdateExpectedWinChance;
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

        bet.OnManagedBetClosed += ClearColumnBet;
    }

    private void ClearColumnBet()
    {
        columnBet.OnManagedBetClosed -= ClearColumnBet;

        columnBet = null;
        riskSlider.SetSliderValue(0);
        expectedWinSlider.SetSliderValue(50);
        publicInterestProgressBar.CurrentValue = 0;

        riskSlider.DisableSlider();
        expectedWinSlider.DisableSlider();
        publicInterestGraphicsDisabler.DisableGraphics();

        ActivateHighlight();
    }

    private void LoadPlayDay()
    {
        playDay.text = columnBet.SportEvent.Day.ToString();
        playHour.text = GameCalendarUtility.GetFormattedHour(columnBet.SportEvent.Hour);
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

    private void LoadOdds()
    {
        homeTeamOdds.text = columnBet.HomeOfferedOdds.ToString();

        awayTeamOdds.text = columnBet.AwayOfferedOdds.ToString();
    }

    private void LoadWinningChances()
    {
        string homeChances = $"{columnBet.ExpectedProbabilities.HomeWinProbability * 100f} %";
        homeTeamWinngingChances.text = homeChances;

        string awayChances = $"{100f - (columnBet.ExpectedProbabilities.HomeWinProbability * 100f)} %";
        awayTeamWinngingChances.text = awayChances;

        expectedWinSlider.SetSliderValue(columnBet.ExpectedProbabilities.HomeWinProbability * 100f);
    }

    private void LoadRiskLevel()
    {
        riskText.text = RiskLevelUtility.GetRiskLevelText(columnBet.RiskLevel);

        riskSlider.SetSliderValue(columnBet.RiskLevel);
    }

    private void LoadPublicInterest()
    {
        string publicInterest = $"{columnBet.PublicInterest} %";
        publicInterestText.text = publicInterest;

        publicInterestProgressBar.CurrentValue = columnBet.PublicInterest;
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

        float awayWin = 1f - homeWin;

        columnBet.SetExpectedProbabilities(homeWin, awayWin);

        LoadOdds();

        LoadWinningChances();
    }
}
