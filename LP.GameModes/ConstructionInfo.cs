namespace LP.GameModes;

public record ConstructionInfo<TPosition>(IConstruction Construction, TPosition position, TilePosition size) {
    public IConstruction Construction { get; } = Construction;
    public TPosition Position { get; } = position;
    public TilePosition Size { get; } = size;
}