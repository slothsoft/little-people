namespace LP;

public record PeopDescriptor(string Id, Func<long, IPeop> Factory) : IHasId {

    public string Id { get; set; } = Id;
    public Func<long, IPeop> Factory { get; set; } = Factory;
    
    // Needs config 
    public float HungerDepletionPerSecond { get; set; }

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}