namespace LP.GodotGame.ConstructionVisuals;

public record ConstructionVisual(string Id) : IHasId<string> {

    public string Id { get; set; } = Id;

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}