using Godot;

namespace LP.GodotGame.Common.Physics;

/// <summary>
/// A capsule is a vertical rectangle with a half circle on the top and bottom. 💊
/// For a horizontal version with the circles left and right, see the <tt>StadiumShapeDefinition</tt>. 🏟️
/// </summary>
public class CapsuleShapeDefinition(Vector2 position, Vector2 size) : IShapeDefinition
{
    public CapsuleShapeDefinition(float x, float y, float width, float height) : this(new Vector2(x, y),
        new Vector2(width, height))
    {
    }

    public CollisionShape2D CreateCollisionShape(float scale)
    {
        var center = position + size / 2;
        return new CollisionShape2D
        {
            Position = center,
            Shape = new CapsuleShape2D
            {
                Radius = scale * size.X / 2,
                Height = scale * size.Y,
            },
        };
    }

    public Vector2[] CreateApproximatePolygon(float scale = 1)
    {
        const int segments = 12;

        var scaledSize = size * scale;
        var radius = scaledSize.X / 2;
        var center = position + size / 2;

        var halfStraight = scaledSize.Y / 2 - radius;

        var points = new List<Vector2>();

        // top half circle
        for (var i = 0; i <= segments; i++)
        {
            var angle = Mathf.Pi + i * Mathf.Pi / segments;
            points.Add(center + new Vector2(
                Mathf.Cos(angle) * radius,
                -halfStraight + Mathf.Sin(angle) * radius
            ));
        }

        // bottom half circle
        for (var i = 0; i <= segments; i++)
        {
            var angle = i * Mathf.Pi / segments;
            points.Add(center + new Vector2(
                Mathf.Cos(angle) * radius,
                halfStraight + Mathf.Sin(angle) * radius
            ));
        }

        return points.ToArray();
    }
}