namespace LP;

public static class ConstructionManagerExtensions {
    extension(IConstructionProvider service)
    {
        public ConstructionDescriptor GetByType(Type constructionType) {
            return service.FindAll().Single(p => p.ConstructionType == constructionType);
        }
    }

    public static string GetGameObjectId(this Type constructionType) => "slothsoft." + constructionType.Name.PascalCaseToKebabCase();
}