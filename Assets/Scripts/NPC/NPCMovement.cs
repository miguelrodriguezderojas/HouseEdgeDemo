using UnityEngine;
using UnityEngine.AI;

public class NPCMovement
{
    private readonly NavMeshAgent agent;

    public float Speed => agent.velocity.magnitude;

    private const float ArriveDistance = 0.2f;

    public NPCMovement(NavMeshAgent agent)
    {
        this.agent = agent;
    }

    public void GoTo(Vector3 destination)
    {
        agent.updateRotation = true;
        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void Stop()
    {
        agent.updateRotation = false;
        agent.isStopped = true;
    }

    public bool HasReachedDestination()
    {
        return !agent.pathPending &&
               agent.remainingDistance <= ArriveDistance &&
               (!agent.hasPath || agent.velocity.sqrMagnitude < 0.01f);
    }
}
