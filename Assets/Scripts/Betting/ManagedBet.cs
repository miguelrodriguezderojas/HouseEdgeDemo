using UnityEngine;

public class ManagedBet
{
    public SportEventData SportEvent { get; private set; }

    public ManagedBetState State { get; private set; }

    public int RiskLevel { get; private set; }

    public MatchProbabilities ExpectedProbabilities { get; private set; }

    public float PublicInterest {  get; private set; }

    public float HomeOfferedOdds { get; private set; }

    public float AwayOfferedOdds { get; private set; }

    public ManagedBet(SportEventData sportEvent)
    {
        SportEvent = sportEvent;
        State = ManagedBetState.Configuring;
        ExpectedProbabilities = new MatchProbabilities(sportEvent.MatchProbabilities);
        RiskLevel = 0;
        PublicInterest = CalculatePublicInterest();
        HomeOfferedOdds = CalculateBetOdd(sportEvent.MatchProbabilities.HomeWinProbability);
        AwayOfferedOdds = CalculateBetOdd(sportEvent.MatchProbabilities.AwayWinProbability);
    }

    public void SetRiskLevel(int riskLevel)
    {
        RiskLevel = riskLevel;

        UpdateBetOdds();
    }

    public void SetExpectedProbabilities(float homeWinProbability, float awayWinProbability)
    {
        ExpectedProbabilities.HomeWinProbability = homeWinProbability;
        ExpectedProbabilities.AwayWinProbability = awayWinProbability;

        UpdateBetOdds();
    }

    private float CalculatePublicInterest()
    {
        const float minInterest = 0.20f;
        const float maxInterest = 0.80f;

        float normalizedRisk = (RiskLevel + 3f) / 6f;

        return Mathf.Lerp(minInterest, maxInterest, normalizedRisk);
    }

    private void UpdateBetOdds()
    {
        HomeOfferedOdds = CalculateBetOdd(ExpectedProbabilities.HomeWinProbability);
        AwayOfferedOdds = CalculateBetOdd(ExpectedProbabilities.AwayWinProbability);
    }

    private float CalculateBetOdd(float winProbability)
    {
        const float minMargin = 0.0f;
        const float maxMargin = 0.3f;
        const float minOdd = 1.01f;

        float normalizedRisk = (RiskLevel + 3f) / 6f;

        float desiredMargin = Mathf.Lerp(maxMargin, minMargin, normalizedRisk);

        float maxAllowedMargin = (1f / (winProbability * minOdd)) - 1f;

        float houseMargin = Mathf.Min(desiredMargin, maxAllowedMargin);

        float odd = 1f / (winProbability * (1f + houseMargin));

        odd = Mathf.Round(odd * 100f) / 100f;

        return Mathf.Max(odd, minOdd);
    }
}

public enum ManagedBetState
{
    Configuring,
    Open,
    Closed,
    Settled
}