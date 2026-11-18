using LP.Constructions.Resources;

namespace LP.Constructions;

public class ConstructionsComponent : IGameComponent {

    public string Id { get; } = $"slothsoft.{nameof(ConstructionsComponent)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionRegistry constructionRegistry) {
        constructionRegistry.RegisterDefault<GeneralSlide>();
        constructionRegistry.RegisterDefault<PeopleSource>(new ConstructionConfig {
            ConsumesPeople = false,
            ProducesPeople = true,
        });

        constructionRegistry.RegisterDefault<ResourceSource>();
        constructionRegistry.RegisterDefault<RockySource>();
        constructionRegistry.RegisterDefault<Warehouse>(new ConstructionConfig {
            ConsumesPeople = false,
            ProducesPeople = false,
            ConsumesInventory = ConstructionConfig.EntireInventory,
        });

        constructionRegistry.RegisterDefault<WoodenSource>();
    }

    public void RegisterServices(IServiceManager serviceManager) {
        // nothing to do
    }
}