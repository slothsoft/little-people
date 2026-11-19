namespace LP;

public record ConstructionDescriptor(
    string Id,
    Func<IConstruction> Factory,
    Type ConstructionType,
    ConstructionConfig? Config = null) : IHasId {

    public string Id { get; set; } = Id;
    public Func<IConstruction> Factory { get; set; } = Factory;
    public Type ConstructionType { get; set; } = ConstructionType;
    public ConstructionConfig Config { get; set; } = Config ?? new ConstructionConfig();

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}