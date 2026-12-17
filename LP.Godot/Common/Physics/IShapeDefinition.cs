using Godot;

namespace LP.GodotGame.Common.Physics;

/// <summary>
/// A general shape definition that is able to create a <tt>CollisionShape2D</tt>.
/// </summary>
public interface IShapeDefinition
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="scale">makes the shape slightly bigger or smaller, depending on if the margin is positive or negative.</param>
    /// <returns></returns>
    CollisionShape2D CreateCollisionShape(float scale = 1f);
    
    /// <summary>
    /// To be used as a light occluder for now, so no worries if this doesn't fit 100%.
    /// </summary>
    /// <param name="scale">makes the shape slightly bigger or smaller, depending on if the margin is positive or negative.</param>
    /// <returns></returns>
    Vector2[] CreateApproximatePolygon(float scale = 1f);
}