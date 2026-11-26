using Godot;

namespace LP.GodotGame.Physics;

public interface IShapeDefinition
{
    CollisionShape2D CreateCollisionShape();
}