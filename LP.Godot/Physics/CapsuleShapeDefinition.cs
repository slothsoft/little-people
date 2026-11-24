using Godot;

namespace LP.GodotGame.Physics;

public class CapsuleShapeDefinition(Vector2 position, float radius, float height, float rotation = 0f): IShapeDefinition
{
    public CollisionShape2D CreateCollisionShape()
    {
        var center = position + new Vector2(height / 2, radius); // TODO: wie swaped x and y here => remove rotation as parameter and always use 90° 
        return new CollisionShape2D
        {
            Position = new Vector2(center.X - 0.5f, center.Y - 0.5f),
            Rotation = rotation,
            Shape = new CapsuleShape2D
            {
                Radius = radius,
                Height = height,
            },
        };
    }
}