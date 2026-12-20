namespace LP;

public record PeopDescriptor(string Id, Func<long, IPeop> Factory) : IHasId {

    public string Id { get; set; } = Id;
    public Func<long, IPeop> Factory { get; set; } = Factory;
    
    // Needs config 
    public NeedDescriptor Hunger { get; set; } = new("eating");
    public NeedDescriptor Fatigue { get; set; } = new("sleeping");

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}