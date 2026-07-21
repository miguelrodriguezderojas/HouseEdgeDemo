using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Blackboard : MonoBehaviour
{
    List<BlackboardColumn> columns;

    [SerializeField]
    private AudioClip drawColumnClip;

    [SerializeField]
    private AudioClip clearColumnClip;

    private void Awake()
    {
        columns = GetComponentsInChildren<BlackboardColumn>().ToList();
        foreach (BlackboardColumn column in columns)
        {
            column.SetBlackboard(this);
        }
    }

    public void StartManagingBet(BlackboardColumn column, SportEventData sportEvent)
    {
        ManagedBet managedBet = BettingManager.Instance.StartManagingBet(sportEvent);

        if (managedBet == null)
            return;

        column.SetColumnBet(managedBet);

        AudioManager.Instance.PlayClipOneShot(drawColumnClip);
    }

    public void StopManagingBet()
    {
        AudioManager.Instance.PlayClipOneShot(clearColumnClip);
    }
}
