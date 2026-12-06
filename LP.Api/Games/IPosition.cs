namespace LP;

public interface IPosition
{
    TilePosition ToTilePosition();
    WorldPosition ToWorldPosition();
    IEnumerable<IPosition> GenerateTilePositions(IPosition size);
}