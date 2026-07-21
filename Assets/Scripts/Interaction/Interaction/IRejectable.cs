public interface IRejectable{
    
    void Reject(Player player);

    bool CanReject { get; }
}
