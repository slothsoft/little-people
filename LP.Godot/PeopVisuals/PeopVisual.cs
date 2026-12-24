using Godot;
using LP.GodotGame.Common.Animations;
using LP.GodotGame.Common.Physics;

namespace LP.GodotGame.PeopVisuals;

public record PeopVisual(string Id, Texture2D Texture, PhysicsDefinition Physics, int TileCount = 3) : IHasId<string>
{
	public const string PropertyBodyColor = "bodyColor";
	public const string PropertyTileIndex = "tileIndex";
	public const string PropertyName = "name";
		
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
	public int TileCount { get; } = TileCount;
	public PhysicsDefinition Physics { get; } = Physics;
	
	public ICollection<KeyValuePair<PeopAnimationView.Type, IAnimation>> Animations { get; set; } =
		new Dictionary<PeopAnimationView.Type, IAnimation>
		{
			//{ PeopAnimationView.Type.Default , Default },
		};
	public ICollection<KeyValuePair<PeopAnimationView.Type, IAnimationTexture>> AnimationTextures { get; set; } =
		new Dictionary<PeopAnimationView.Type, IAnimationTexture>
		{
			//{ PeopAnimationView.Type.Default , Default },
		};

	public bool IsSameAs(IHasId<string> other)
	{
		return GetType() == other.GetType() && Id == other.Id;
	}
}
