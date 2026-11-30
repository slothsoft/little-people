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
    /// <param name="margin">makes the shape slightly bigger or smaller, depending on if the margin is positive or negative.</param>
    /// <returns></returns>
    CollisionShape2D CreateCollisionShape(float margin = 0f);
}