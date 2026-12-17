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

    public CollisionShape2D CreateCollisionShape(float scale)
    {
        var center = position + size / 2;
        return new CollisionShape2D
        {
            Position = center,
            Shape = new RectangleShape2D
            {
                Size = scale * size
            }
        };
    }

    public Vector2[] CreateApproximatePolygon(float scale = 1)
    {
        var center = position + size / 2;
        var halfSize = size * scale / 2;

        return
        [
            center + new Vector2(-halfSize.X, -halfSize.Y),
            center + new Vector2( halfSize.X, -halfSize.Y),
            center + new Vector2( halfSize.X,  halfSize.Y),
            center + new Vector2(-halfSize.X,  halfSize.Y)
        ];
    }
}