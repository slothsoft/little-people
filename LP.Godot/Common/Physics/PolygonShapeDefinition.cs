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
    
    public CollisionShape2D CreateCollisionShape()
    {
        var min = points.Aggregate((a, b) => new Vector2(Mathf.Min(a.X, b.X), Mathf.Min(a.Y, b.Y)));
        var max = points.Aggregate((a, b) => new Vector2(Mathf.Max(a.X, b.X), Mathf.Max(a.Y, b.Y)));

        var center = (min + max) / 2;
        return new CollisionShape2D
        {
            //Position = new Vector2(center.X - 0.5f, center.Y - 0.5f),
            Shape = new ConvexPolygonShape2D
            {
                Points = points.Select(p => p - center).ToArray()
            },
        };
    }
}