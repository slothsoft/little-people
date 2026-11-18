namespace LP;

public static class GameContextExtensions {
    public static ConstructionDescriptor GetByType(this IConstructionProvider provider, Type constructionType) {
        return provider.FindAll().Single(p => p.ConstructionType == constructionType);
    }
}