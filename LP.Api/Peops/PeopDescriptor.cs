namespace LP;

public record PeopDescriptor(string Id, Func<long, IPeop> Factory) : IHasId {
    // Needs config 
    public NeedDescriptor Hunger { get; init; } = new("eating");
    public NeedDescriptor Fatigue { get; init; } = new("sleeping");
    public NeedDescriptor Suffocation { get; init; } = NeedDescriptor.NoNeed("breathing");

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}