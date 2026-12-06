using LP.Constructions.Resources;

namespace LP.Constructions;

public class BaseConstructionsComponent : IGameComponent {

    public string Id { get; } = $"slothsoft.{nameof(BaseConstructionsComponent)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionRegistry constructionRegistry) {
        constructionRegistry.Register(ConstructionDescriptor.OfType<PeopleSource>(new PeopleSourceResourceCost()));
        
        constructionRegistry.Register(ConstructionDescriptor.OfType<WoodenSource>(new Dictionary<string, int>
        {
            { ResourceIds.IdStone, 10 },
        }, new ConstructionDescriptorData
        {
            AllowedTileKinds = [ TileKind.WoodySpot ],
        }));
        
        constructionRegistry.Register(ConstructionDescriptor.OfType<RockySource>(new Dictionary<string, int>
        {
            { ResourceIds.IdLog, 10 },
        }, new ConstructionDescriptorData
        {
            AllowedTileKinds = [ TileKind.RockySpot ],
        }));
        
        constructionRegistry.Register(ConstructionDescriptor.OfType<ResourceSource>(new Dictionary<string, int>(), new ConstructionDescriptorData
        {
            ShowInMenu = false,
        }));
        
        constructionRegistry.Register(ConstructionDescriptor.OfType<Warehouse>(new Dictionary<string, int>
        {
            { ResourceIds.IdLog, 10 },
            { ResourceIds.IdStone, 20 },
        }));
    }

    public void RegisterServices(IServiceManager serviceManager) {
        // nothing to do
    }
}