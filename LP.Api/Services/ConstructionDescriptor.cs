namespace LP;

public record ConstructionDescriptor(string Id, IConstructionMapper Mapper, Func<IConstruction> Factory) : IHasId {
    public string Id { get; init; } = Id;
    public IConstructionMapper Mapper { get; init; } = Mapper;
    public Func<IConstruction> Factory { get; init; } = Factory;
}