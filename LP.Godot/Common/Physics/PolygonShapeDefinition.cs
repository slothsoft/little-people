using Godot;

namespace LP.GodotGame.Common.Physics;

/// <summary>
/// Do not use too many points, probably triangles is enough? 📐
/// </summary>
public class PolygonShapeDefinition(params Vector2[] points): IShapeDefinition
{
    public PolygonShapeDefinition(params float[] xy) : this(Enumerable.Range(0, xy.Length / 2).Select(i => new Vector2(xy[2 * i], xy[(2 * i) + 1])).ToArray())
    {
    
    }
    
    public CollisionShape2D CreateCollisionShape(float scale)
    {
        var (polygon, center) = CreateScaledPolygonAndCenter(scale);
        return new CollisionShape2D
        {
            Position = center,
            Shape = new ConvexPolygonShape2D
            {
                Points = polygon,
            },
        };
    }

    public Vector2[] CreateApproximatePolygon(float scale = 1)
    {
        var (polygon, center) = CreateScaledPolygonAndCenter(scale);
        return polygon.Select(p => center + p).ToArray();
    }
    
    private (Vector2[] scaled,  Vector2 center) CreateScaledPolygonAndCenter(float scale = 1)
    {
        var min = points.Aggregate((a, b) => new Vector2(Mathf.Min(a.X, b.X), Mathf.Min(a.Y, b.Y)));
        var max = points.Aggregate((a, b) => new Vector2(Mathf.Max(a.X, b.X), Mathf.Max(a.Y, b.Y)));

        var center = (min + max) / 2;
        return (points.Select(p => (p - center) * scale).ToArray(), center);
    }
}