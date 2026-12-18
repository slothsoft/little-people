using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Utils;

namespace LP.GodotGame.Common.Physics;

public static class PhysicsDefinitionExtensions
{
    private static readonly Color ColorRigid = new(0, 255, 0, 0.33f);
    private static readonly Color ColorStatic = new(255, 0, 0, 0.33f);
    private static readonly Color ColorArea = new(255, 255, 0, 0.25f);
    
    extension(PhysicsDefinition physicsDefinition)
    {
        public void ApplyTo(LightOccluder2D node, float margin = 0, Vector2? targetSize = null)
        {
            targetSize ??= BoardView.TileDisplaySize.ToVector2();
            
            node.Occluder = new OccluderPolygon2D
            {
                Polygon = physicsDefinition.Shape.CreateApproximatePolygon(1 + margin)
            };
            node.Position *= targetSize.Value;
            node.Scale = targetSize.Value;
        }
        
        public CollisionShape2D ApplyTo(RigidBody2D node, Vector2? targetSize = null)
        {
            var result = physicsDefinition.ApplyToBase(node, targetSize, ColorRigid);
            node.PhysicsMaterialOverride  = physicsDefinition.CreatePhysicsMaterial();
            node.Mass = physicsDefinition.Mass;
            return result;
        }

        public CollisionShape2D ApplyTo(StaticBody2D node, Vector2? targetSize = null)
        {
            var result = physicsDefinition.ApplyToBase(node, targetSize, ColorStatic);
            node.PhysicsMaterialOverride = physicsDefinition.CreatePhysicsMaterial();
            return result;
        }
        
        public CollisionShape2D ApplyTo(Area2D node, float margin = 0, Vector2? targetSize = null)
        {
            targetSize ??= BoardView.TileDisplaySize.ToVector2();

            var collisionShape = physicsDefinition.Shape.CreateCollisionShape(1 + margin);
            collisionShape.Position *= targetSize.Value;
            collisionShape.Scale = targetSize.Value;
            collisionShape.DebugColor = ColorArea;
            collisionShape.ZIndex = node.ZIndex - 1;
            node.AddChild(collisionShape);
            return  collisionShape;
        }

        private CollisionShape2D ApplyToBase(PhysicsBody2D node, Vector2? targetSize, Color debugColor)
        {
            targetSize ??= BoardView.TileDisplaySize.ToVector2();

            var collisionShape = physicsDefinition.Shape.CreateCollisionShape();
            collisionShape.Position *= targetSize.Value;
            collisionShape.Scale = targetSize.Value;
            collisionShape.DebugColor = debugColor;
            collisionShape.ZIndex = node.ZIndex + 1;
            node.AddChild(collisionShape);
            return collisionShape;
        }
        
        private PhysicsMaterial CreatePhysicsMaterial()
        {
            return new PhysicsMaterial
            {
                Friction = physicsDefinition.Friction,
                Bounce = physicsDefinition.Bounce,
            };
        }
    }
}