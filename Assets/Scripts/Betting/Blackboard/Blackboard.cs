using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Blackboard : MonoBehaviour
{
    List<BlackboardColumn> columns;

    private void Awake()
    {
        columns = GetComponentsInChildren<BlackboardColumn>().ToList();
        foreach (BlackboardColumn column in columns)
        {
            column.SetBlackboard(this);
        }
    }

    public void StartManagingBet(BlackboardColumn column)
    {
        SportEventData relatedEvent = column.GetArticleCutout().GetArticle().RelatedEvent;

        ManagedBet managedBet = BettingManager.Instance.StartManagingBet(relatedEvent);

        if (managedBet == null)
            return;

        column.SetColumnBet(managedBet);
    }
}
