using System.Collections.Generic;
using UnityEngine;

public class NPCBetSelector
{
    public ManagedBet SelectBet(NPCBettingController npcBetting, IReadOnlyList<ManagedBet> managedBets)
    {
        List<ManagedBet> candidates = new();

        foreach (ManagedBet managedBet in managedBets)
        {
            if (npcBetting.HasRejectedBet(managedBet))
                continue;

            float interest = managedBet.PublicInterest;

            float roll = Random.Range(0f, 100f);

            if (roll <= interest)
            {
                candidates.Add(managedBet);
            }
            else
            {
                npcBetting.RejectBet(managedBet);
            }
        }

        if (candidates.Count == 0)
            return null;

        return candidates[Random.Range(0, candidates.Count)];
    }
}