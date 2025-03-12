namespace LP;

public record ConstructionDescriptor(
    string Id,
    Func<IConstruction> Factory,
    Type ConstructionType) : IHasId {
    public string Id { get; init; } = Id;
    public Func<IConstruction> Factory { get; init; } = Factory;
    public Type ConstructionType { get; init; } = ConstructionType;
}