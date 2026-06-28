using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour, IGameSystem
{
    public static NPCManager Instance { get; private set; }

    private readonly List<NPC> npcs = new();
    private readonly List<NPCHouse> houses = new();

    private void Awake()
    {
        Instance = this;
    }

    public IEnumerator Initialize()
    {
        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        AssignHouses();

        yield break;
    }

    public void RegisterNPC(NPC npc)
    {
        if (!npcs.Contains(npc))
            npcs.Add(npc);
    }

    public void UnregisterNPC(NPC npc)
    {
        npcs.Remove(npc);
    }

    public void RegisterHouse(NPCHouse house)
    {
        if(!houses.Contains(house))
            houses.Add(house);
    }

    public void UnregisterHouse(NPCHouse house)
    {
        houses.Remove(house);
    }

    private void AssignHouses()
    {
        foreach (NPC npc in npcs)
        {
            NPCHouse house = GetAvailableHouse();

            if (house == null)
            {
                Debug.LogWarning("No houses available for NPC.");
                continue;
            }

            npc.Initialize(house);
        }
    }

    private NPCHouse GetAvailableHouse()
    {
        List<NPCHouse> available = houses.FindAll(h => h.HasSpace);

        if (available.Count == 0)
            return null;

        return available[Random.Range(0, available.Count)];
    }
}