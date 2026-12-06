using Godot;

namespace LP.GodotGame.Common.Physics;

/// <summary>
/// A circle has always the same width and height. 🟢 
/// </summary>
public class CircleShapeDefinition(Vector2 topLeft, float radius) : IShapeDefinition
{
    public CollisionShape2D CreateCollisionShape(float scale)
    {
        var diameter = radius * scale * 2;
        return new CollisionShape2D
        {
            Position = topLeft + new Vector2(diameter / 2, diameter / 2),
            Shape = new CircleShape2D
            {
                Radius = diameter / 2,
            }
        };
    }
}