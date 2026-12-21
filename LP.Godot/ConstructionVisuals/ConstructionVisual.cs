using Godot;
using LP.GodotGame.Common.Physics;

namespace LP.GodotGame.ConstructionVisuals;

public record ConstructionVisual(string Id, Texture2D Texture, PhysicsDefinition Physics, string DisplayNameKey, int TileCount = 3) : IHasId<string> {

	public const string PropertyTileIndex = "tileIndex";
	public const string PropertyName = "name";
	
	public static ConstructionVisual OfType<TConstruction>(PhysicsDefinition physics) where TConstruction : IConstruction {
		return new ConstructionVisual(
			Id: typeof(TConstruction).GetGameObjectId(),
			Texture: GD.Load<Texture2D>($"res://Assets/Constructions/{typeof(TConstruction).Name}.png"),
			Physics: physics,
			DisplayNameKey: $"CONSTRUCTION_{typeof(TConstruction).Name}"
		);
	}
	
	public string Id { get; } = Id;
	public Texture2D Texture { get; } = Texture;
	public int TileCount { get; } = TileCount;
	public PhysicsDefinition Physics { get; } = Physics;
	
	// TODO: it's probably a good idea to test all possible constructions in tests - if we find a way to initialize Godot in tests 
	// note: I found a way, see integration tests
	public string DisplayNameKey { get; } = DisplayNameKey;
	public string DisplayName => TranslationServer.Singleton.Translate(DisplayNameKey);
	

	public bool IsSameAs(IHasId<string> other) {
		return GetType() == other.GetType() && Id == other.Id;
	}
}
