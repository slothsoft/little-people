namespace LP.Constructions;

public class ClassicConstructionsComponent : IGameComponent {

    public string Id { get; } = $"slothsoft.{nameof(ClassicConstructionsComponent)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionRegistry constructionRegistry) {
        constructionRegistry.Register(ConstructionDescriptor.OfType<GeneralSlide>(new Dictionary<string, int>
        {
            { ResourceIds.IdLog, 1 },
        }));
    }

    public void RegisterServices(IServiceManager serviceManager) {
        // nothing to do
    }
}