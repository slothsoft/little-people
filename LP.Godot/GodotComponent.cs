using Godot;
using LP.GodotGame.ConstructionVisuals;

namespace LP.GodotGame;

public class GodotComponent : IGameComponent {

    public string Id { get; } = $"slothsoft.{nameof(GodotComponent)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionRegistry constructionRegistry)
    {
        GD.Print("Godot Extension initialisiert");
    }

    public void RegisterServices(IServiceManager serviceManager)
    {
        serviceManager.Register(ServiceDescriptor.ForType(typeof(ConstructionVisualManager)));
        GD.Print("Godot Extension initialisiert");
    }
}