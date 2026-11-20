namespace LP.Constructions;

public class ClassicConstructionsComponent : IGameComponent {

    public string Id { get; } = $"slothsoft.{nameof(ClassicConstructionsComponent)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionRegistry constructionRegistry) {
        constructionRegistry.RegisterDefault<GeneralSlide>();
    }

    public void RegisterServices(IServiceManager serviceManager) {
        // nothing to do
    }
}