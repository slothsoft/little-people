using Godot;

namespace LP.GodotGame.ConstructionVisuals;

public record ConstructionVisual(string Id, Texture2D Texture) : IHasId<string> {

	public static ConstructionVisual OfType<TConstruction>() where TConstruction : IConstruction {
		return new ConstructionVisual(
			Id: typeof(TConstruction).GetGameObjectId(),
			Texture: GD.Load<Texture2D>($"res://Assets/Constructions/{typeof(TConstruction).Name}.png")
		);
	}
	
	public string Id { get; } = Id;
	public Texture2D Texture { get; } = Texture;

	public bool IsSameAs(IHasId<string> other) {
		return GetType() == other.GetType() && Id == other.Id;
	}
}
