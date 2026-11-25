using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Utils;

namespace LP.GodotGame.Physics;

public static class PhysicsDefinitionExtensions
{
    private static readonly Color ColorRigid = new(0, 255, 0, 0.33f);
    private static readonly Color ColorStatic = new(255, 0, 0, 0.33f);
    
    public static void ApplyTo(this PhysicsDefinition physicsDefinition, RigidBody2D node, Vector2? targetSize = null)
    {
        physicsDefinition.ApplyToBase(node, targetSize, ColorRigid);
        node.PhysicsMaterialOverride  = physicsDefinition.CreatePhysicsMaterial();
        node.Mass = physicsDefinition.Mass;
    }

    public static void ApplyTo(this PhysicsDefinition physicsDefinition, StaticBody2D node, Vector2? targetSize = null)
    {
        physicsDefinition.ApplyToBase(node, targetSize, ColorStatic);
        node.PhysicsMaterialOverride = physicsDefinition.CreatePhysicsMaterial();
    }

    private static void ApplyToBase(this PhysicsDefinition physicsDefinition, PhysicsBody2D node, Vector2? targetSize, Color debugColor)
    {
        targetSize ??= BoardView.TileDisplaySize.ToVector2();

        var collisionShape = physicsDefinition.Shape.CreateCollisionShape();
        collisionShape.Position *= targetSize.Value;
        collisionShape.Scale = targetSize.Value;
        collisionShape.DebugColor = debugColor;
        collisionShape.ZIndex = node.ZIndex + 1;
        node.AddChild(collisionShape);
    }
}