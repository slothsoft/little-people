using Godot;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.ResourceVisuals;

namespace LP.GodotGame;

public partial class GodotComponent
{
    internal static ResourceVisualManager CreateEditorResourceVisualManager()
    {
        var result = new ResourceVisualManager();
        RegisterResources(result);
        return result;
    }
    
    private static void RegisterResources(ResourceVisualManager visualManager)
    {
        visualManager.Register(ResourceVisual.OfId(ResourceIds.IdLog,
            new PhysicsDefinition(new CircleShapeDefinition(new Vector2(0.06f, 0.06f), 0.45f))));
        visualManager.Register(ResourceVisual.OfId(ResourceIds.IdStone,
            new PhysicsDefinition(new StadiumShapeDefinition(0.02f, 0.26f, 0.96f, 0.45f))));
    }
}
