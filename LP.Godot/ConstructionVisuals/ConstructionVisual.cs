using Godot;
using LP.GodotGame.Common.Physics;

namespace LP.GodotGame.ConstructionVisuals;

public record ConstructionVisual(string Id, Texture2D Texture, PhysicsDefinition Physics, string displayNameKey) : IHasId<string> {

	public static ConstructionVisual OfType<TConstruction>(PhysicsDefinition physics) where TConstruction : IConstruction {
		return new ConstructionVisual(
			Id: typeof(TConstruction).GetGameObjectId(),
			Texture: GD.Load<Texture2D>($"res://Assets/Constructions/{typeof(TConstruction).Name}.png"),
			Physics: physics,
			displayNameKey: $"CONSTRUCTION_{typeof(TConstruction).Name}"
		);
	}
	
	public string Id { get; } = Id;
	public Texture2D Texture { get; } = Texture;
	public PhysicsDefinition Physics { get; } = Physics;
	
	// TODO: it's probably a good idea to test all possible constructions in tests - if we find a way to initialize Godot in tests
	public string DisplayNameKey { get; } = displayNameKey;
	public string DisplayName => TranslationServer.Singleton.Translate(DisplayNameKey);
	

	public bool IsSameAs(IHasId<string> other) {
		return GetType() == other.GetType() && Id == other.Id;
	}
}
