using Godot;
using LP.Constructions;
using LP.Constructions.Resources;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.ConstructionVisuals;
using LP.GodotGame.PeopVisuals;
using LP.GodotGame.ResourceVisuals;

namespace LP.GodotGame;

public partial class GodotComponent : IGameComponent {

    public string Id => $"slothsoft.{nameof(GodotComponent)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionRegistry constructionRegistry)
    {
    }

    public void RegisterServices(IServiceManager serviceManager)
    {
        serviceManager.Register(ServiceDescriptor.ForType(typeof(ConstructionVisualManager)));
        RegisterConstructions(serviceManager.GetSingleton<ConstructionVisualManager>());
        
        serviceManager.Register(ServiceDescriptor.ForType(typeof(ResourceVisualManager)));
        RegisterResources(serviceManager.GetSingleton<ResourceVisualManager>());
        
        serviceManager.Register(ServiceDescriptor.ForType(typeof(PeopVisualManager)));
        RegisterPeops(serviceManager.GetSingleton<PeopVisualManager>());
    }
    
    private static void RegisterPeops(PeopVisualManager visualManager)
    {
       visualManager.Register(PeopVisual.OfId(PeopIds.IdBirb, 
           new PhysicsDefinition(new PolygonShapeDefinition(0.66f, 0.04f, 0.87f, 0.89f, 0.08f, 0.67f))));
    }
}