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

    public CollisionShape2D CreateCollisionShape(float scale)
    {
        var center = position + size / 2; 
        return new CollisionShape2D
        {
            Position = center,
            Rotation = Mathf.Pi / 2,
            Shape = new CapsuleShape2D
            {
                Height = scale * size.X,
                Radius = scale * size.Y / 2,
            },
        };
    }

    public Vector2[] CreateApproximatePolygon(float scale = 1)
    {
        const int segments = 12;

        var scaledSize = size * scale;
        var radius = scaledSize.Y / 2;
        var center = position + size / 2;

        var halfStraight = scaledSize.X / 2 - radius;

        var points = new List<Vector2>();

        // Rechte Rundung
        for (var i = 0; i <= segments; i++)
        {
            var angle = -Mathf.Pi / 2 + i * Mathf.Pi / segments;
            points.Add(center + new Vector2(
                halfStraight + Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius
            ));
        }

        // Linke Rundung
        for (var i = 0; i <= segments; i++)
        {
            var angle = Mathf.Pi / 2 + i * Mathf.Pi / segments;
            points.Add(center + new Vector2(
                -halfStraight + Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius
            ));
        }

        return points.ToArray();
    }
}