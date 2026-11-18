using LP.GodotGame.ConstructionVisuals;

namespace LP.GodotGame;

public class GodotExtension : IGameExtension {

    public string Id { get; } = $"slothsoft.{nameof(GodotExtension)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionCollection constructionCollection) {
    }

    public void RegisterServices(IServiceCollection serviceCollection) {
        serviceCollection.Register(new ServiceDescriptor(typeof(ConstructionVisualManager)));
    }
}