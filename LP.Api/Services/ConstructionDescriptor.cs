namespace LP;

public record ConstructionDescriptor(
    string Id,
    IToDictionaryMapper Mapper,
    Func<IConstruction> Factory,
    Type ConstructionType) : IHasId {
    public string Id { get; init; } = Id;
    public IToDictionaryMapper Mapper { get; init; } = Mapper;
    public Func<IConstruction> Factory { get; init; } = Factory;
    public Type ConstructionType { get; init; } = ConstructionType;
}