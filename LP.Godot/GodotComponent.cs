using Godot;
using LP.Constructions;
using LP.Constructions.Resources;
using LP.GodotGame.ConstructionVisuals;
using LP.GodotGame.Physics;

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
    }
    
    private static void RegisterConstructions(ConstructionVisualManager visualManager)
    {
        visualManager.Register(ConstructionVisual.OfType<WoodenSource>(
            new PhysicsDefinition(new CapsuleShapeDefinition(new Vector2(0.05f, 0.12f), 0.11f, 0.90f, Mathf.Pi / 2))));
        visualManager.Register(ConstructionVisual.OfType<PeopleSource>(
            new PhysicsDefinition(new RectangleShapeDefinition(0.3f, 0.74f, 0.94f, 0.14f))));
        visualManager.Register(ConstructionVisual.OfType<WoodenSource>(
            new PhysicsDefinition(new CapsuleShapeDefinition(new Vector2(0.02f, 0.76f), 0.1f, 0.96f, Mathf.Pi / 2))));
        visualManager.Register(ConstructionVisual.OfType<RockySource>(
            new PhysicsDefinition(new CapsuleShapeDefinition(new Vector2(0.03f, 0.75f), 0.07f, 0.94f, Mathf.Pi / 2))));
    }
}