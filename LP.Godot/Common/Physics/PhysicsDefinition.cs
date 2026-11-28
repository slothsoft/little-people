namespace LP.GodotGame.Common.Physics;

/// <summary>
/// A general physics definition to programmatically configure <tt>StaticBody2D</tt> and <tt> RigidBody2D</tt>.
/// </summary>
public record PhysicsDefinition(IShapeDefinition Shape)
{
    public IShapeDefinition Shape { get; set; } = Shape;

    public float Friction { get; set; } = 1; // from 0 = none to 1 = high 
    public float Bounce { get; set; } = 0; // from 0 = without to 1 = max
    public float Mass { get; set; } = 1; // in kg
}