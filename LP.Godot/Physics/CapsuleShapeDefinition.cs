using Godot;

namespace LP.GodotGame.Physics;

public class CapsuleShapeDefinition(Vector2 position, float radius, float height, float rotation = 0f): IShapeDefinition
{
    public CollisionShape2D CreateCollisionShape()
    {
        return new CollisionShape2D
        {
            Position = position,
            Rotation = rotation,
            Shape = new CapsuleShape2D
            {
                Radius = radius,
                Height = height,
            },
        };
    }
}