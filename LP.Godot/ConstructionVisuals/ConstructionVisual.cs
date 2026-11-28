using Godot;
using LP.GodotGame.Common.Physics;

namespace LP.GodotGame.ConstructionVisuals;

public record ConstructionVisual(string Id, Texture2D Texture, PhysicsDefinition Physics) : IHasId<string> {

	public static ConstructionVisual OfType<TConstruction>(PhysicsDefinition physics) where TConstruction : IConstruction {
		return new ConstructionVisual(
			Id: typeof(TConstruction).GetGameObjectId(),
			Texture: GD.Load<Texture2D>($"res://Assets/Constructions/{typeof(TConstruction).Name}.png"),
			physics
		);
	}
	
	public string Id { get; } = Id;
	public Texture2D Texture { get; } = Texture;
	public PhysicsDefinition Physics { get; } = Physics;
	

	public bool IsSameAs(IHasId<string> other) {
		return GetType() == other.GetType() && Id == other.Id;
	}
}
