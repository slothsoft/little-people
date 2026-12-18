using Godot;

namespace LP.GodotGame.Common.Controllers;

[Tool]
public partial class NodePicker : Node
{
    public TNode2D? PickObject<TNode2D>(Vector2 mousePosition) where TNode2D : Node2D
    {
        var globalPosition =
            GetViewport().GetCanvasTransform().AffineInverse() * mousePosition;
        
        var query = new PhysicsPointQueryParameters2D
        {
            Position = globalPosition,
            CollideWithBodies = true,
            CollideWithAreas = true,
            CollisionMask = uint.MaxValue
        };

        var hits = GetViewport()
            .World2D
            .DirectSpaceState
            .IntersectPoint(query);
        
        foreach (var hit in hits)
        {
            var collider = hit["collider"].AsGodotObject();
            if (collider is TNode2D node)
            {
                return node;
            }
        }

        return null;
    }
}