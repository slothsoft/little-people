using Godot;
using LP.GodotGame.Physics;

namespace LP.GodotGame.ResourceVisuals;

public record ResourceVisual(string Id, Texture2D Texture, PhysicsDefinition Physics) : IHasId<string>
{
    public static readonly ResourceVisual Default = new(
        Id: "any",
        Texture: GD.Load<Texture2D>($"res://Assets/Resources/box.png"),
        new PhysicsDefinition(new CircleShapeDefinition(new Vector2(0.06f, 0.06f), 0.45f)));

    public static ResourceVisual OfId(string id, PhysicsDefinition physics)
    {
        return new ResourceVisual(
            Id: id,
            Texture: GD.Load<Texture2D>($"res://Assets/Resources/{id}.png"),
            physics
        );
    }

    public string Id { get; } = Id;
    public Texture2D Texture { get; } = Texture;
    public PhysicsDefinition Physics { get; } = Physics;

    public bool IsSameAs(IHasId<string> other)
    {
        return GetType() == other.GetType() && Id == other.Id;
    }
}