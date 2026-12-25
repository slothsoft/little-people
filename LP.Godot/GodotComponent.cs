using Godot;
using LP.Constructions;
using LP.Constructions.Resources;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common.Animations;
using LP.GodotGame.Common.Animations.Impl;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.ConstructionVisuals;
using LP.GodotGame.PeopVisuals;
using LP.GodotGame.ResourceVisuals;
using LP.GodotGame.Utils;
using LP.Services;

namespace LP.GodotGame;

public partial class GodotComponent : AbstractGameComponent {

    public override string Id => $"slothsoft.{nameof(GodotComponent)}";
    public override ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public override void RegisterServices(IServiceManager serviceManager)
    {
        serviceManager.Register(ServiceDescriptor.ForType(typeof(ConstructionVisualManager)));
        RegisterConstructions(serviceManager.GetSingleton<ConstructionVisualManager>());
        
        serviceManager.Register(ServiceDescriptor.ForType(typeof(ResourceVisualManager)));
        RegisterResources(serviceManager.GetSingleton<ResourceVisualManager>());
        
        serviceManager.Register(ServiceDescriptor.ForType(typeof(PeopVisualManager)));
        RegisterPeops(serviceManager.GetSingleton<PeopVisualManager>());
    }
    
    internal static PeopVisualManager CreateEditorPeopVisualManager()
    {
        var result = new PeopVisualManager();
        RegisterPeops(result);
        return result;
    }
    
    private static void RegisterPeops(PeopVisualManager visualManager)
    {
        var birbVisual = PeopVisual.OfId(PeopIds.IdBirb,
            new PhysicsDefinition(new PolygonShapeDefinition(0.05f, 0.81f, 0.95f, 0.84f, 0.50f, 0.10f)));
        birbVisual.Animations.Add(new KeyValuePair<PeopAnimationView.Type, IAnimation>(PeopAnimationView.Type.Eating, new EatingCrumbsAnimation
        {
            Color = Colors.SaddleBrown,
            Position = BoardView.PeopDisplaySize.ToVector2() / 2 + new Vector2(0, BoardView.PeopDisplaySize.Y / 4),
        }));
       visualManager.Register(birbVisual);
    }
}