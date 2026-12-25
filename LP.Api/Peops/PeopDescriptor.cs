namespace LP;

public record PeopDescriptor(string Id, Func<long, IPeop> Factory) : IHasId {
    // Needs config 
    public NeedDescriptor Hunger { get; init; } = new(ICanEat.DefaultState);
    public NeedDescriptor Fatigue { get; init; } = new(ICanSleep.DefaultState);
    public NeedDescriptor Suffocation { get; init; } = NeedDescriptor.NoNeed(ICanBreathe.DefaultState);

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}