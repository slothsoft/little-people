namespace LP;

public record ConstructionDescriptor(
    string Id,
    Func<IConstruction> Factory,
    IResourceCost ResourceCosts, 
    Type ConstructionType) : ConstructionDescriptorData, IHasId {
    
    public static ConstructionDescriptor OfType<TConstruction>(IDictionary<string, int> resourceCosts, ConstructionDescriptorData? constructionConfig = null)
        where TConstruction : class, IConstruction, new() {
        return OfType<TConstruction>(() => new TConstruction(), resourceCosts, constructionConfig);
    }

    public static ConstructionDescriptor OfType<TConstruction>(Func<IConstruction> factory, IDictionary<string, int> resourceCosts, ConstructionDescriptorData? constructionConfig = null)
        where TConstruction : class, IConstruction {
        return OfType<TConstruction>(factory, new ResourceCost(resourceCosts), constructionConfig);
    }
    
    public static ConstructionDescriptor OfType<TConstruction>(IResourceCost resourceCosts, ConstructionDescriptorData? constructionConfig = null)
        where TConstruction : class, IConstruction, new() {
        return OfType<TConstruction>(() => new TConstruction(), resourceCosts, constructionConfig);
    }

    public static ConstructionDescriptor OfType<TConstruction>(Func<IConstruction> factory, IResourceCost resourceCosts, ConstructionDescriptorData? constructionConfig = null)
        where TConstruction : class, IConstruction {
        
        constructionConfig ??= new ConstructionDescriptorData();
        return new ConstructionDescriptor(
            Id: typeof(TConstruction).GetGameObjectId(),
            Factory: factory,
            ResourceCosts: resourceCosts,
            ConstructionType: typeof(TConstruction)) {
            
            ShowInMenu = constructionConfig.ShowInMenu,
            Group = constructionConfig.Group,
            AllowedTileKinds = constructionConfig.AllowedTileKinds,
        };
    }

    public string Id { get; set; } = Id;
    public Func<IConstruction> Factory { get; set; } = Factory;
    public Type ConstructionType { get; set; } = ConstructionType;
    public IResourceCost ResourceCosts { get; set; } = ResourceCosts;

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}