using LP.Constructions.Resources;

namespace LP.Constructions;

public class BaseConstructionsComponent : IGameComponent {

    public string Id { get; } = $"slothsoft.{nameof(BaseConstructionsComponent)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionRegistry constructionRegistry) {
        constructionRegistry.RegisterDefault<PeopleSource>(new ConstructionConfig {
            ConsumesPeople = false,
            ProducesPeople = true,
        });
        constructionRegistry.RegisterDefault<WoodenSource>();
        constructionRegistry.RegisterDefault<RockySource>();
        constructionRegistry.RegisterDefault<ResourceSource>(new ConstructionConfig
        {
            ShowInMenu = false,
        });
        constructionRegistry.RegisterDefault<Warehouse>(new ConstructionConfig {
            ConsumesPeople = false,
            ProducesPeople = false,
            ConsumesInventory = ConstructionConfig.EntireInventory,
        });
    }

    public void RegisterServices(IServiceManager serviceManager) {
        // nothing to do
    }
}