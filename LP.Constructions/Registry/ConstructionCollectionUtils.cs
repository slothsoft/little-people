namespace LP.Constructions.Registry;

public static class ConstructionCollectionUtils {
    public static ConstructionDescriptor RegisterDefault<TConstruction>(this IConstructionCollection collection)
        where TConstruction : class, IConstruction, new() {
        return collection.RegisterDefault<TConstruction>(() => new TConstruction());
    }

    public static ConstructionDescriptor RegisterDefault<TConstruction>(this IConstructionCollection collection, Func<IConstruction> factory)
        where TConstruction : class, IConstruction {
        var result = new ConstructionDescriptor(
            Id: "slothsoft." + typeof(TConstruction).Name.PascalCaseToKebabCase(),
            Mapper: new PropertyToDictionaryMapper<TConstruction>(),
            Factory: factory,
            ConstructionType: typeof(TConstruction)) {
        };

        collection.Register(result);
        return result;
    }
}