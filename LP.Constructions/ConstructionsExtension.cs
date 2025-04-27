using LP.Constructions.Registry;
using LP.Constructions.Resources;

namespace LP.Constructions;

public class ConstructionsExtension : IGameExtension {

    public string Id { get; } = $"slothsoft.{nameof(ConstructionsExtension)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionCollection constructionCollection) {
        constructionCollection.RegisterDefault<GeneralSlide>();
        constructionCollection.RegisterDefault<PeopleSource>(new ConstructionConfig {
            ConsumesPeople = false,
            ProducesPeople = true,
        });

        constructionCollection.RegisterDefault<ResourceSource>();
        constructionCollection.RegisterDefault<RockySource>();
        constructionCollection.RegisterDefault<Warehouse>(new ConstructionConfig {
            ConsumesPeople = false,
            ProducesPeople = false,
            ConsumesInventory = ConstructionConfig.EntireInventory,
        });

        constructionCollection.RegisterDefault<WoodenSource>();
    }

    public void RegisterServices(IServiceCollection serviceCollection) {
        // nothing to do
    }
}