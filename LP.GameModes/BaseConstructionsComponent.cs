using LP.Constructions;
using LP.Constructions.Resources;
using LP.Services;

namespace LP.GameModes;


public class BaseConstructionsComponent : AbstractGameComponent
{
    public override string Id { get; } = $"slothsoft.{nameof(BaseConstructionsComponent)}";
    public override ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public override void RegisterConstructions(IConstructionRegistry constructionRegistry) {
        constructionRegistry.Register(ConstructionDescriptor.OfType<PeopleSource>(new PeopleSourceResourceCost()));
        constructionRegistry.Register(ConstructionDescriptor.OfType<UnknownPeopleSource>(new PeopleSourceResourceCost()));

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
}