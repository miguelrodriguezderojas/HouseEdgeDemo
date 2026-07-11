using System;
using Unity.VisualScripting;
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

    public event Action OnManagedBetClosed;

    public ManagedBet(SportEventData sportEvent)
    {
        SportEvent = sportEvent;
        State = ManagedBetState.Configuring;
        ExpectedProbabilities = new MatchProbabilities(sportEvent.MatchProbabilities);
        RiskLevel = 0;
        PublicInterest = CalculatePublicInterest(sportEvent.Tier);
        HomeOfferedOdds = CalculateBetOdd(sportEvent.MatchProbabilities.HomeWinProbability);
        AwayOfferedOdds = CalculateBetOdd(sportEvent.MatchProbabilities.AwayWinProbability);
    }

    public void CloseManagedBet()
    {
        State = ManagedBetState.Closed;
        OnManagedBetClosed?.Invoke();
        BettingManager.Instance.RemoveManagedBet(this);
    }

    public float GetOdds(SportEventWinner winner)
    {
        if (winner == SportEventWinner.Home)
            return HomeOfferedOdds;

        return AwayOfferedOdds;
    }

    public void SetRiskLevel(int riskLevel)
    {
        RiskLevel = riskLevel;

        UpdateBetOdds();
        UpdatePublicInterest();
    }

    public void SetExpectedProbabilities(float homeWinProbability, float awayWinProbability)
    {
        ExpectedProbabilities.HomeWinProbability = homeWinProbability;
        ExpectedProbabilities.AwayWinProbability = awayWinProbability;

        UpdateBetOdds();
    }

    private void UpdatePublicInterest()
    {
        PublicInterest = CalculatePublicInterest(SportEvent.Tier);
    }

    private float CalculatePublicInterest(SportEventTier tier)
    {
        const int minInterest = 1;
        const int maxInterest = 100;

        int baseInterest = BettingManager.Instance.baseBetInterest;

        int tierInterest = GetTierInterest(tier);

        int riskInterest = GetRiskInterest();

        int totalInterest = baseInterest + tierInterest + riskInterest;

        return Mathf.Clamp(totalInterest, minInterest, maxInterest);
    }

    private int GetRiskInterest()
    {
        return RiskLevel * 10;
    }

    private int GetTierInterest(SportEventTier tier)
    {
        int interest = 0;

        switch (tier)
        {
            case SportEventTier.National:
                interest = 20;
                break;
            case SportEventTier.International:
                interest = 40;
                break;
        }

        return interest;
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