using UnityEngine;

public class NPCBrain
{
    private readonly NPC npc;
    private readonly NPCBrainState state = new();

    private Transform player;

    private float RepathPlayerSearchFrecuence = 3f;

    public NPCBrain(NPC npc)
    {
        this.npc = npc;

        state.State = NPCState.AtHome;

        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public void Update(float deltaTime)
    {
        switch (state.State)
        {
            case NPCState.Idle:
                UpdateIdle(deltaTime);
                break;

            case NPCState.Wandering:
                UpdateWalking();
                break;

            case NPCState.GoingHome:
                UpdateGoingHome();
                break;

            case NPCState.SearchingPlayer:
                UpdateSearchingPlayer(deltaTime);
                break;

            case NPCState.StandingTowardsPlayer:
                UpdateStandingTowardsPlayer(deltaTime);
                break;
        }
    }

    private void UpdateIdle(float deltaTime)
    {
        state.Timer -= deltaTime;

        if (state.Timer > 0f)
            return;

        StartWandering();
    }

    private void UpdateWalking()
    {
        if (!npc.Movement.HasReachedDestination())
            return;

        EnterIdle();
    }

    private void UpdateGoingHome()
    {
        if (!npc.Movement.HasReachedDestination())
            return;

        EnterHouse();
    }

    private void UpdateSearchingPlayer(float deltaTime)
    {
        state.Timer -= deltaTime;

        if (state.Timer > 0f)
            return;

        Vector3 destination = NavigationManager.Instance.GetRandomPoint(player.position, 4f);

        npc.Movement.GoTo(destination);
    }

    private void UpdateStandingTowardsPlayer(float deltaTime)
    {
        state.Timer -= deltaTime;

        RotateTowardsPlayer(deltaTime);

        if (state.Timer > 0f)
            return;

        StartWandering();
    }

    private const float RotationSpeed = 180f; // grados por segundo

    private void RotateTowardsPlayer(float deltaTime)
    {
        if (player == null)
            return;

        Vector3 direction = player.transform.position - npc.transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        npc.transform.rotation = Quaternion.RotateTowards(
            npc.transform.rotation,
            targetRotation,
            RotationSpeed * deltaTime);
    }

    public void GoHome()
    {
        if (state.State == NPCState.StandingTowardsPlayer || state.State == NPCState.SearchingPlayer)
            return;

        state.State = NPCState.GoingHome;

        npc.Movement.GoTo(npc.House.Entrance.position);
    }

    private void EnterHouse()
    {
        npc.gameObject.SetActive(false);

        state.State = NPCState.AtHome;

        npc.House.AddExitNPC(this);
    }

    public void ExitHouse()
    {
        npc.gameObject.SetActive(true);

        npc.transform.position = npc.House.Entrance.position;
        npc.transform.forward = npc.House.Entrance.forward;

        StartWandering();
    }

    public void EnterStandTowardsPlayer(float timer)
    {
        state.State = NPCState.StandingTowardsPlayer;

        state.Timer = timer;

        npc.Movement.Stop();
    }

    private void EnterIdle()
    {
        state.State = NPCState.Idle;

        npc.Movement.Stop();

        state.Timer = Random.Range(5, 10);            
    }

    public void StartWandering()
    {
        state.State = NPCState.Wandering;

        Vector3 destination = NavigationManager.Instance.GetRandomPoint(npc.transform.position, 40f);

        npc.Movement.GoTo(destination);
    }  

    public void StartSearchingPlayer()
    {
        if(state.State == NPCState.AtHome)
        {
            npc.House.ForceNPCExitHouse(this);
        }

        state.State = NPCState.SearchingPlayer;
        state.Timer = RepathPlayerSearchFrecuence;

        Vector3 destination = NavigationManager.Instance.GetRandomPoint(player.position, 4f);

        npc.Movement.GoTo(destination);
    }

    public void ExitSearchingPlayer()
    {
        StartWandering();
    }
}

public class NPCBrainState
{
    public NPCState State;
    public float Timer;
}

public enum NPCState
{
    Idle,
    AtHome,
    Wandering,
    GoingHome,
    SearchingPlayer,
    StandingTowardsPlayer
}
