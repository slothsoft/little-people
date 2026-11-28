using Godot;

namespace LP.GodotGame.Common.Physics;

/// <summary>
/// A general rectangle shape. 🟩 
/// </summary>
public class RectangleShapeDefinition(Vector2 position, Vector2 size) : IShapeDefinition
{
    public RectangleShapeDefinition(float x, float y, float width, float height) : this(new Vector2(x, y), new Vector2(width, height))
    {
        
    }

    public CollisionShape2D CreateCollisionShape()
    {
        var center = position + size / 2;
        return new CollisionShape2D
        {
            Position = new Vector2(center.X - 0.5f, center.Y - 0.5f),
            Shape = new RectangleShape2D
            {
                Size = size
            }
        };
    }
}