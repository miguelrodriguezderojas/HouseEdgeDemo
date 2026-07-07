public class ManagedBet
{
    public SportEventData SportEvent { get; private set; }

    public ManagedBetState State { get; private set; }

    public ManagedBet(SportEventData sportEvent)
    {
        SportEvent = sportEvent;
        State = ManagedBetState.Configuring;
    }
}

public enum ManagedBetState
{
    Configuring,
    Open,
    Closed,
    Settled
}