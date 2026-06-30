public interface IInteractionInfo
{
    bool CanInteract(PlayerInteraction player);

    string InteractionText { get; }
}