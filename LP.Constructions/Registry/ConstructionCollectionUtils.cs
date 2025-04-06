namespace LP.Constructions.Registry;

public static class ConstructionCollectionUtils {
    public static ConstructionDescriptor RegisterDefault<TConstruction>(this IConstructionCollection collection,
        ConstructionConfig? constructionConfig = null)
        where TConstruction : class, IConstruction, new() {
        return collection.RegisterDefault<TConstruction>(() => new TConstruction(), constructionConfig);
    }

    public static ConstructionDescriptor RegisterDefault<TConstruction>(this IConstructionCollection collection, Func<IConstruction> factory,
        ConstructionConfig? constructionConfig = null)
        where TConstruction : class, IConstruction {
        var result = new ConstructionDescriptor(
            Id: "slothsoft." + typeof(TConstruction).Name.PascalCaseToKebabCase(),
            Factory: factory,
            ConstructionType: typeof(TConstruction)) {
            ConstructionConfig = constructionConfig ?? new ConstructionConfig(),
        };

        collection.Register(result);
        return result;
    }
}