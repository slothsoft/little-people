namespace LP;

public record ConstructionDescriptor(
    string Id,
    Func<IConstruction> Factory,
    Type ConstructionType,
    ConstructionConfig? ConstructionConfig = null) : IHasId {

    public string Id { get; set; } = Id;
    public Func<IConstruction> Factory { get; set; } = Factory;
    public Type ConstructionType { get; set; } = ConstructionType;
    public ConstructionConfig ConstructionConfig { get; set; } = ConstructionConfig ?? new ConstructionConfig();

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}