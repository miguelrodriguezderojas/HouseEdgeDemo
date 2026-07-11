public class NPCBet
{
    public NPC NPC { get; }

    public ManagedBet ManagedBet { get; }

    public SportEventWinner SelectedWinner { get; }

    public int BetAmount { get; }

    public float Odds { get; }

    public int PotentialWinnings => (int)(BetAmount * Odds);

    public NPCBet(
        NPC npc,
        ManagedBet managedBet,
        SportEventWinner selectedWinner,
        int betAmount,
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