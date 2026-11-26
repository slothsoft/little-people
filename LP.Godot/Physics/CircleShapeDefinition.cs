using Godot;

namespace LP.GodotGame.Physics;

public class CircleShapeDefinition(Vector2 topLeft, float radius) : IShapeDefinition
{
    public CollisionShape2D CreateCollisionShape()
    {
        return new CollisionShape2D
        {
            Position = new Vector2(topLeft.X, topLeft.Y),
            Shape = new CircleShape2D
            {
                Radius = radius
            }
        };
    }
}