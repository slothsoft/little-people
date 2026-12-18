using Godot;
using LP.GodotGame.Common.Physics;

namespace LP.GodotGame.PeopVisuals;

public record PeopVisual(string Id, Texture2D Texture, PhysicsDefinition Physics) : IHasId<string>
{
	public static readonly PeopVisual Default = new(
		Id: "any",
		Texture: GD.Load<Texture2D>($"res://Assets/Peops/unknown.png"),
		new PhysicsDefinition(new CircleShapeDefinition(new Vector2(0.06f, 0.06f), 0.45f)));

	public static PeopVisual OfId(string id, PhysicsDefinition physics)
	{
		var diffuse = GD.Load<Texture2D>($"res://Assets/Peops/{id}.png");
		var normal = GD.Load<Texture2D>($"res://Assets/Peops/{id}-normal.png");

		var texture = normal == null
			? diffuse
			: new CanvasTexture
			{
				DiffuseTexture = diffuse,
				NormalTexture = normal
			};

		return new PeopVisual(
			Id: id,
			Texture: texture,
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
