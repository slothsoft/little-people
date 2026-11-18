namespace LP.GameModes;

public record ConstructionInfo(IConstruction Construction) {
    public IConstruction Construction { get; } = Construction;
}

public record ConstructionInfo<TPosition>(IConstruction Construction, TPosition Position, TilePosition Size) : ConstructionInfo(Construction)
{
    public TPosition Position { get; } = Position;
    public TilePosition Size { get; } = Size;
}