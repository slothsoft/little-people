using Godot;

namespace LP.GodotGame.Common.Physics;

/// <summary>
/// A circle has always the same width and height. 🟢 
/// </summary>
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