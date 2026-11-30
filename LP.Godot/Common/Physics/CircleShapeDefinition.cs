using Godot;

namespace LP.GodotGame.Common.Physics;

/// <summary>
/// A circle has always the same width and height. 🟢 
/// </summary>
public class CircleShapeDefinition(Vector2 topLeft, float radius) : IShapeDefinition
{
    public CollisionShape2D CreateCollisionShape(float margin)
    {
        return new CollisionShape2D
        {
            Position = topLeft * (1 - margin / 2.0f),
            Shape = new CircleShape2D
            {
                Radius = (1 + margin) * radius
            }
        };
    }
}