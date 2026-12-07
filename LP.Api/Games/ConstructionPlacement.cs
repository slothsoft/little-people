namespace LP;

public record ConstructionPlacement(IConstruction Construction, IPosition Position, TilePosition Size)
{
    public IConstruction Construction { get; } = Construction;
    public IPosition Position { get; } = Position;
    public TilePosition Size { get; } = Size;
}