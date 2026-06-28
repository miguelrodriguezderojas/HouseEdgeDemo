using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class NPCHouse : MonoBehaviour
{
    [SerializeField]
    private Transform entrance;

    public Transform Entrance => entrance;

    [SerializeField]
    private int houseCapacity;

    private List<NPC> assignedNPCs = new();

    public bool HasSpace => assignedNPCs.Count < houseCapacity;

    public bool TryAddResident(NPC npc)
    {
        if (!HasSpace)
            return false;

        assignedNPCs.Add(npc);

        return true;
    }

    private void OnEnable()
    {
        NPCManager.Instance.RegisterHouse(this);
    }

    private void OnDisable()
    {
        NPCManager.Instance.UnregisterHouse(this);
    }
}
