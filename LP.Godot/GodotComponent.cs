using Godot;
using LP.Constructions;
using LP.Constructions.Resources;
using LP.GodotGame.ConstructionVisuals;

namespace LP.GodotGame;

public class GodotComponent : IGameComponent {

    public string Id { get; } = $"slothsoft.{nameof(GodotComponent)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionRegistry constructionRegistry)
    {
    }

    public void RegisterServices(IServiceManager serviceManager)
    {
        serviceManager.Register(ServiceDescriptor.ForType(typeof(ConstructionVisualManager)));
        
        var visualManager = serviceManager.GetSingleton<ConstructionVisualManager>();
        visualManager.Register(ConstructionVisual.OfType<Warehouse>());
        visualManager.Register(ConstructionVisual.OfType<PeopleSource>());
        visualManager.Register(ConstructionVisual.OfType<WoodenSource>());
        visualManager.Register(ConstructionVisual.OfType<RockySource>());
    }
}