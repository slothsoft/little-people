namespace LP;

public static class ManagerExtensions {
    public static ConstructionDescriptor GetByType(this IConstructionProvider service, Type constructionType) {
        return service.FindAll().Single(p => p.ConstructionType == constructionType);
    }
    
    public static ConstructionDescriptor RegisterDefault<TConstruction>(this IConstructionRegistry registry,
        ConstructionConfig? constructionConfig = null)
        where TConstruction : class, IConstruction, new() {
        return registry.RegisterDefault<TConstruction>(() => new TConstruction(), constructionConfig);
    }

    public static ConstructionDescriptor RegisterDefault<TConstruction>(this IConstructionRegistry registry, Func<IConstruction> factory,
        ConstructionConfig? constructionConfig = null)
        where TConstruction : class, IConstruction {
        var result = new ConstructionDescriptor(
            Id: typeof(TConstruction).GetGameObjectId(),
            Factory: factory,
            ConstructionType: typeof(TConstruction)) {
            ConstructionConfig = constructionConfig ?? new ConstructionConfig(),
        };

        registry.Register(result);
        return result;
    }

    public static string GetGameObjectId(this Type constructionType) => "slothsoft." + constructionType.Name.PascalCaseToKebabCase();
}