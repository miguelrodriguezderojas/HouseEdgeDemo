using UnityEngine;

public class ManagedBet
{
    public SportEventData SportEvent { get; private set; }

    public ManagedBetState State { get; private set; }

    public int RiskLevel;

    public MatchOdds ExpectedMatchOdds;

    public float PublicInterest {  get; private set; }

    public ManagedBet(SportEventData sportEvent)
    {
        SportEvent = sportEvent;
        State = ManagedBetState.Configuring;
        ExpectedMatchOdds = new MatchOdds(sportEvent.MatchOdds);
        RiskLevel = 0;
        PublicInterest = CalculatePublicInterest();
    }

    private float CalculatePublicInterest()
    {
        const float minInterest = 0.20f;
        const float maxInterest = 0.80f;

        float normalizedRisk = (RiskLevel + 3f) / 6f;

        return Mathf.Lerp(minInterest, maxInterest, normalizedRisk);
    }
}

public enum ManagedBetState
{
    Configuring,
    Open,
    Closed,
    Settled
}