using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    public NPCBrain Brain { get; private set; }
    public NPCMovement Movement { get; private set; }
    public NPCAnimator Animation { get; private set; }

    private Animator animator;

    public NPCHouse House { get; private set; }

    private NavMeshAgent agent;

    public void Initialize(NPCHouse house)
    {
        agent = gameObject.GetComponent<NavMeshAgent>();
        animator = gameObject.GetComponent<Animator>();

        Movement = new NPCMovement(agent);
        Animation = new NPCAnimator(animator, Movement);
        
        Brain = new NPCBrain(this);

        House = house;

        house.TryAddResident(this);
    }

    private void Update()
    {
        Brain?.Update(Time.deltaTime);

        Animation?.Update();
    }

    private void OnEnable()
    {
        NPCManager.Instance.RegisterNPC(this);
    }

    private void OnDisable()
    {
        NPCManager.Instance.UnregisterNPC(this);
    }
}

public enum NPCState
{
    Idle,
    Walking
}

public enum NPCPlace
{
    Street,
    Home
}
