using Godot;

namespace LP.GodotGame.Common.Physics;

/// <summary>
/// A capsule is a vertical rectangle with a half circle on the top and bottom. 💊
/// For a horizontal version with the circles left and right, see the <tt>StadiumShapeDefinition</tt>. 🏟️
/// </summary>
public class CapsuleShapeDefinition(Vector2 position, Vector2 size): IShapeDefinition
{
    public CapsuleShapeDefinition(float x, float y, float width, float height) : this(new Vector2(x, y), new Vector2(width, height))
    {
    
    }
    
    public CollisionShape2D CreateCollisionShape()
    {
        var center = position + size / 2; 
        return new CollisionShape2D
        {
            Position = new Vector2(center.X - 0.5f, center.Y - 0.5f),
            Shape = new CapsuleShape2D
            {
                Radius = size.X / 2,
                Height = size.Y,
            },
        };
    }
}