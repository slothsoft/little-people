using LP.Constructions.Registry;
using LP.Constructions.Resources;

namespace LP.Constructions;

public class ConstructionsExtension : IGameExtension {

    public string Id { get; } = $"slothsoft.{nameof(ConstructionsExtension)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionCollection constructionCollection) {
        constructionCollection.RegisterDefault<PeopleSource>();
        // TODO: implement structures with non-default constructor
        constructionCollection.RegisterDefault<PeopSlide>();
        // constructionCollection.RegisterDefault<ResourceSlide>();
        constructionCollection.RegisterDefault<RockySource>();
        constructionCollection.RegisterDefault<WoodenSource>();
    }

    public void RegisterServices(IServiceCollection serviceCollection) {
        // nothing to do
    }
}