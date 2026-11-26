using Godot;

namespace LP.GodotGame.Physics;

public record PhysicsDefinition(IShapeDefinition Shape)
{
    public IShapeDefinition Shape { get; set; } = Shape;

    public float Friction { get; set; } = 1; // from 0 = none to 1 = high 
    public float Bounce { get; set; } = 0; // from 0 = without to 1 = max
    public float Mass { get; set; } = 1; // in kg
    
    public PhysicsMaterial CreatePhysicsMaterial()
    {
        return new PhysicsMaterial
        {
            Friction = Friction,
            Bounce = Bounce,
        };
    }
}