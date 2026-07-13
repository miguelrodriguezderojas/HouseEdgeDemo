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

    private Transform NPCsParent;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator Initialize()
    {
        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        NPCsParent = GetSceneNPCsParent();

        CreateNPCs();

        TimeManager.Instance.OnDayStateChanged += ProcessDayStateChanges;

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

    private void CreateNPCs()
    {
        foreach(NPCHouse house in houses)
        {
            while (house.HasSpace)
            {
                SpawnNPC(house);

            }
        }
    }

    private void SpawnNPC(NPCHouse house)
    {

        if (house == null)
        {
            Debug.LogWarning("No houses available for NPC.");
            return;
        }

        var npcPrefab = Instantiate(npcCitizenTypes[Random.Range(0, npcCitizenTypes.Count)], house.Entrance.transform.position, Quaternion.identity, NPCsParent);

        NPC npc = npcPrefab.GetComponent<NPC>();

        npc.Initialize(house);
    }

    private Transform GetSceneNPCsParent()
    {
        GameObject parent = GameObject.Find("NPCsParent");
        return parent.transform;
    }

    private void ProcessDayStateChanges(DayState dayState)
    {
        switch (dayState)
        {
            case DayState.Day:
                StartHousesDequeue();
                break;

            case DayState.Night:
                SendNPCsHome();
                break;
        }
    }

    private void StartHousesDequeue()
    {
        foreach (NPCHouse house in houses)
        {
            house.StartExitNPC();
        }
    }

    private void SendNPCsHome()
    {
        foreach (NPC npc in npcs)
        {
            npc.Brain.GoHome();
        }
    }
}