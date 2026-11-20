namespace LP;

public record ConstructionDescriptor(
    string Id,
    Func<IConstruction> Factory,
    Type ConstructionType,
    ConstructionConfig? Config = null) : IHasId {
    
    public static ConstructionDescriptor OfType<TConstruction>(ConstructionConfig? constructionConfig = null)
        where TConstruction : class, IConstruction, new() {
        return OfType<TConstruction>(() => new TConstruction(), constructionConfig);
    }

    public static ConstructionDescriptor OfType<TConstruction>(Func<IConstruction> factory, ConstructionConfig? constructionConfig = null)
        where TConstruction : class, IConstruction {
        return new ConstructionDescriptor(
            Id: typeof(TConstruction).GetGameObjectId(),
            Factory: factory,
            ConstructionType: typeof(TConstruction)) {
            Config = constructionConfig ?? new ConstructionConfig(),
        };
    }


    public string Id { get; set; } = Id;
    public Func<IConstruction> Factory { get; set; } = Factory;
    public Type ConstructionType { get; set; } = ConstructionType;
    public ConstructionConfig Config { get; set; } = Config ?? new ConstructionConfig();

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}