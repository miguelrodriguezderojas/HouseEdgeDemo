using UnityEngine;
using UnityEngine.AI;

public class NPCMovement
{
    private readonly NavMeshAgent agent;

    public float Speed => agent.velocity.magnitude;

    public bool HasReachedDestination =>
        !agent.pathPending &&
        agent.remainingDistance <= agent.stoppingDistance;

    public NPCMovement(NavMeshAgent agent)
    {
        this.agent = agent;
    }

    public void GoTo(Vector3 destination)
    {
        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void Stop()
    {
        agent.isStopped = true;
    }
}
