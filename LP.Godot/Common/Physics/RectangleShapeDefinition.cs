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

    public CollisionShape2D CreateCollisionShape(float margin)
    {
        var center = position + size / 2;
        return new CollisionShape2D
        {
            Position = center,
            Shape = new RectangleShape2D
            {
                Size = (1 + margin) * size
            }
        };
    }
}