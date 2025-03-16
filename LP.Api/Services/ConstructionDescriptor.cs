namespace LP;

public record ConstructionDescriptor(string Id, Func<IConstruction> Factory, Type ConstructionType) : IHasId {

    public string Id { get; set; } = Id;
    public Func<IConstruction> Factory { get; set; } = Factory;
    public Type ConstructionType { get; set; } = ConstructionType;

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}