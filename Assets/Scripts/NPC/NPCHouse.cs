using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NPCHouse : MonoBehaviour
{
    [SerializeField]
    private Transform entrance;

    public Transform Entrance => entrance;

    [SerializeField]
    private int houseCapacity;

    public int Capacity => houseCapacity;

    private List<NPC> assignedNPCs = new();

    public int ResidentCount => assignedNPCs.Count;

    public bool HasSpace => assignedNPCs.Count < houseCapacity;

    private float exitInterval = 5f;

    private readonly List<NPCBrain> exitList = new();

    private bool processingQueue;

    public bool TryAddResident(NPC npc)
    {
        if (!HasSpace)
            return false;

        assignedNPCs.Add(npc);

        AddExitNPC(npc.Brain);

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

    public void AddExitNPC(NPCBrain npc)
    {
        exitList.Add(npc);
    }

    public void StartExitNPC()
    {
        StartCoroutine(ProcessExitList());
    }

    private IEnumerator ProcessExitList()
    {
        processingQueue = true;

        while (exitList.Count > 0)
        {
            NPCBrain npc = exitList.FirstOrDefault();

            exitList.Remove(npc);

            npc.ExitHouse();

            yield return new WaitForSeconds(exitInterval);
        }

        processingQueue = false;
    }

    public void ForceNPCExitHouse(NPCBrain npc)
    {
        exitList.Remove(npc);

        npc.ExitHouse();
    }
}
