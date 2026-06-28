using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour, IGameSystem
{
    public static NPCManager Instance { get; private set; }

    private readonly List<NPC> npcs = new();
    private readonly List<NPCHouse> houses = new();

    [SerializeField]
    private List<GameObject> npcCitizenTypes = new();

    [SerializeField]
    private int npcsAmount = 1;

    private Transform NPCsParent;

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
        NPCsParent = GetSceneNPCsParent();

        CreateNPCs();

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

    private NPCHouse GetAvailableHouse()
    {
        List<NPCHouse> available = houses.FindAll(h => h.HasSpace);

        if (available.Count == 0)
            return null;

        return available[Random.Range(0, available.Count)];
    }

    private void CreateNPCs()
    {
        for(int i = 0; i < npcsAmount; i++)
        {
            SpawnNPC();
        }
    }

    private void SpawnNPC()
    {
        NPCHouse house = GetAvailableHouse();

        if (house == null)
        {
            Debug.LogWarning("No houses available for NPC.");
            return;
        }

        var npcPrefab = Instantiate(npcCitizenTypes[Random.Range(0, npcCitizenTypes.Count)], house.Entrance.transform.position, Quaternion.identity, NPCsParent);

        NPC npc = npcPrefab.GetComponent<NPC>();

        RegisterNPC(npc);

        npc.Initialize(house);
    }

    private Transform GetSceneNPCsParent()
    {
        GameObject parent = GameObject.Find("NPCsParent");
        return parent.transform;
    }
}