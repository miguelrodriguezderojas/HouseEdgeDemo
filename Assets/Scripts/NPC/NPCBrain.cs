using Unity.VisualScripting;
using UnityEngine;

public class NPCBrain
{
    private readonly NPC npc;
    private readonly NPCBrainState state = new();

    public NPCBrain(NPC npc)
    {
        this.npc = npc;

        EnterIdle();
    }

    public void Update(float deltaTime)
    {
        switch (state.State)
        {
            case NPCState.Idle:
                UpdateIdle(deltaTime);
                break;

            case NPCState.Walking:
                UpdateWalking();
                break;
        }
    }

    private void UpdateIdle(float deltaTime)
    {
        state.Timer -= deltaTime;

        if (state.Timer > 0f)
            return;

        DecideNextDestination();
    }

    private void UpdateWalking()
    {
        if (!npc.Movement.HasReachedDestination)
            return;

        EnterIdle();
    }

    private void EnterIdle()
    {
        state.State = NPCState.Idle;

        npc.Movement.Stop();

        npc.Animation.PlayRandomIdle();

        if (state.Place == NPCPlace.Home)
            state.Timer = Random.Range(5, 10);
        else
            state.Timer = Random.Range(1, 2);
    }

    private void EnterWalking(Vector3 destination)
    {
        state.State = NPCState.Walking;

        npc.Movement.GoTo(destination);

        npc.Animation.PlayWalk();
    }

    private void DecideNextDestination()
    {
        if (state.Place == NPCPlace.Home)
        {
            GoToStreet();
            return;
        }

        if (Random.value < 0.2f)
            GoHome();
        else
            GoToStreet();
    }

    private void GoHome()
    {
        state.Place = NPCPlace.Home;

        EnterWalking(npc.House.transform.position);
    }

    private void GoToStreet()
    {
        state.Place = NPCPlace.Street;

        Vector3 destination = NavigationManager.Instance.GetRandomPoint(npc.transform.position,40f);

        EnterWalking(destination);
    }
}

public class NPCBrainState
{
    public NPCState State;
    public NPCPlace Place;

    public float Timer;
}
