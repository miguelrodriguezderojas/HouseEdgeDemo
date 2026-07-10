public class NPCBet
{
    public NPC NPC { get; }

    public ManagedBet ManagedBet { get; }

    public SportEventWinner SelectedWinner { get; }

    public float BetAmount { get; }

    public float Odds { get; }

    public float PotentialWinnings => BetAmount * Odds;

    public NPCBet(
        NPC npc,
        ManagedBet managedBet,
        SportEventWinner selectedWinner,
        float betAmount,
        float odds)
    {
        NPC = npc;
        ManagedBet = managedBet;
        SelectedWinner = selectedWinner;
        BetAmount = betAmount;
        Odds = odds;
    }

    public string ToDebugString()
    {
        return
            $"{ManagedBet.SportEvent.HomeTeam.TeamName} vs {ManagedBet.SportEvent.AwayTeam.TeamName}\n" +
            $"Day: {ManagedBet.SportEvent.Day}\n " +
            $"Bet: {SelectedWinner} | {BetAmount:F2}$\n" +
            $"Odds: {Odds:F2} | Win: {PotentialWinnings:F2}$";
    }
}