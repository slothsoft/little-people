namespace LP;

public static class ManagerExtensions {
    extension(IConstructionProvider service)
    {
        public ConstructionDescriptor GetByType(Type constructionType) {
            return service.FindAll().Single(p => p.ConstructionType == constructionType);
        }
    }

    extension(IConstructionRegistry registry)
    {
        public ConstructionDescriptor RegisterDefault<TConstruction>(ConstructionConfig? constructionConfig = null)
            where TConstruction : class, IConstruction, new() {
            return registry.RegisterDefault<TConstruction>(() => new TConstruction(), constructionConfig);
        }

        public ConstructionDescriptor RegisterDefault<TConstruction>(Func<IConstruction> factory, ConstructionConfig? constructionConfig = null) 
            where TConstruction : class, IConstruction
        {
            var result = ConstructionDescriptor.OfType<TConstruction>(factory, constructionConfig);
            registry.Register(result);
            return result;
        }
    }

    public static string GetGameObjectId(this Type constructionType) => "slothsoft." + constructionType.Name.PascalCaseToKebabCase();
}