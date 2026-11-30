using Godot;

namespace LP.GodotGame.Common.Physics;

/// <summary>
/// A stadium is a horizontal rectangle with a half circle on the left and right. 🏟️
/// For a vertical version with the circles top and bottom, see the <tt>CapsuleShapeDefinition</tt>. 💊
/// </summary>
public class StadiumShapeDefinition(Vector2 position, Vector2 size): IShapeDefinition
{
    public StadiumShapeDefinition(float x, float y, float width, float height) : this(new Vector2(x, y), new Vector2(width, height))
    {
        
    }

    public CollisionShape2D CreateCollisionShape(float margin)
    {
        var center = position + size / 2; 
        return new CollisionShape2D
        {
            Position = center,
            Rotation = Mathf.Pi / 2,
            Shape = new CapsuleShape2D
            {
                Height = (1 + margin) * size.X,
                Radius = (1 + margin) * size.Y / 2,
            },
        };
    }
}