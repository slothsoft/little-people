using Godot;

namespace LP.GodotGame.Physics;

public class RectangleShapeDefinition(Vector2 position, Vector2 size) : IShapeDefinition
{
    public RectangleShapeDefinition(float x, float y, float width, float height) : this(new Vector2(x, y), new Vector2(width, height))
    {
        
    }
    
    
    public CollisionShape2D CreateCollisionShape()
    {
        return new CollisionShape2D
        {
            Position = position,
            Shape = new RectangleShape2D
            {
                Size = size
            }
        };
    }
}