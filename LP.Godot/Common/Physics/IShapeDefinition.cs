using Godot;

namespace LP.GodotGame.Common.Physics;

/// <summary>
/// A general shape definition that is able to create a <tt>CollisionShape2D</tt>.
/// </summary>
public interface IShapeDefinition
{
    CollisionShape2D CreateCollisionShape();
}