using UnityEngine;
using UnityEngine.UI;

public class BlackboardColumn : MonoBehaviour
{
    [SerializeField]
    private Transform cutoutParent;

    private Blackboard blackboard;

    private ArticleCutout currentMainCutout;

    [SerializeField]
    private Image highlightImage;

    [SerializeField]
    private WorldSlider riskSlider;

    [SerializeField]
    private WorldSlider expectedWinSlider;

    private ManagedBet columnBet;

    private void Awake()
    {
        riskSlider.DisableSlider();
        expectedWinSlider.DisableSlider();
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

    public ArticleCutout GetArticleCutout()
    {
        return currentMainCutout;
    }

    public bool IsAvailable()
    {
        return currentMainCutout == null;
    }

    public void PlaceCutout(ArticleCutout cutout)
    {
        if (currentMainCutout != null)
            return;

        SportEventData sportEvent = cutout.GetArticle().RelatedEvent;
        if (sportEvent == null)
            return;

        currentMainCutout = cutout;

        //cutout.transform.SetParent(cutoutParent, false);
        cutout.transform.position = cutoutParent.position;
        cutout.transform.rotation = cutoutParent.rotation;
        cutout.transform.forward = cutoutParent.forward;

        DeactivateHighlight();

        blackboard.StartManagingBet(this);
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
        riskSlider.SetSliderValue(bet.RiskLevel);
        expectedWinSlider.SetSliderValue(bet.ExpectedMatchOdds.HomeWinProbability);
        riskSlider.EnableSlider();
        expectedWinSlider.EnableSlider();
    }

    public ManagedBet GetColumnBet()
    {
        return columnBet;
    }

    public void UpdateBetRiskLevel()
    {
        columnBet.RiskLevel = (int)riskSlider.GetSliderValue();
    }

    public void UpdateExpectedWinChance()
    {
        columnBet.ExpectedMatchOdds.HomeWinProbability = expectedWinSlider.GetSliderValue();
        columnBet.ExpectedMatchOdds.AwayWinProbability = 1f - expectedWinSlider.GetSliderValue();
    }
}
