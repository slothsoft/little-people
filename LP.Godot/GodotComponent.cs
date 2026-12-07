using Godot;
using LP.Constructions;
using LP.Constructions.Resources;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.ConstructionVisuals;
using LP.GodotGame.PeopVisuals;
using LP.GodotGame.ResourceVisuals;

namespace LP.GodotGame;

public class GodotComponent : IGameComponent {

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
    
    private static void RegisterConstructions(ConstructionVisualManager visualManager)
    {
        visualManager.Register(ConstructionVisual.OfType<Warehouse>(
            new PhysicsDefinition(new StadiumShapeDefinition(0.05f, 0.12f, 0.90f,0.22f))));
        visualManager.Register(ConstructionVisual.OfType<PeopleSource>(
            new PhysicsDefinition(new RectangleShapeDefinition(0.04f, 0.80f, 0.93f, 0.16f))));
        visualManager.Register(ConstructionVisual.OfType<WoodenSource>(
            new PhysicsDefinition(new StadiumShapeDefinition(0.02f, 0.76f, 0.96f,0.2f))));
        visualManager.Register(ConstructionVisual.OfType<RockySource>(
            new PhysicsDefinition(new StadiumShapeDefinition(0.03f, 0.75f, 0.94f, 0.14f))));
    }
    
    private static void RegisterResources(ResourceVisualManager visualManager)
    {
        visualManager.Register(ResourceVisual.OfId(ResourceIds.IdLog,
            new PhysicsDefinition(new CircleShapeDefinition(new Vector2(0.06f, 0.06f), 0.45f))));
        visualManager.Register(ResourceVisual.OfId(ResourceIds.IdStone,
            new PhysicsDefinition(new RectangleShapeDefinition(0.02f, 0.26f, 0.96f,0.45f))));
    }
    
    private static void RegisterPeops(PeopVisualManager visualManager)
    {
       visualManager.Register(PeopVisual.OfId(PeopIds.IdBirb, 
           new PhysicsDefinition(new PolygonShapeDefinition(0.66f, 0.04f, 0.87f, 0.89f, 0.08f, 0.67f))));
    }
}