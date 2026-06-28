using UnityEngine;

public class NPCAnimator
{
    private readonly Animator animator;
    private readonly NPCMovement movement;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    public NPCAnimator(
        Animator animator,
        NPCMovement movement)
    {
        this.animator = animator;
        this.movement = movement;
    }

    public void Update()
    {
        animator.SetFloat(
            SpeedHash,
            movement.Speed);
    }
}
