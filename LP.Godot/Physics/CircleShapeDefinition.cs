using Godot;

namespace LP.GodotGame.Physics;

public class CircleShapeDefinition(Vector2 position, float radius) : IShapeDefinition
{
    public CollisionShape2D CreateCollisionShape()
    {
        return new CollisionShape2D
        {
            Position = new Vector2(position.X + radius, position.Y + radius),
            Shape = new CircleShape2D
            {
                Radius = radius
            }
        };
    }
}