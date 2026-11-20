namespace LP.GameModes;

public interface IPosition
{
    TilePosition ToTilePosition();
    WorldPosition ToWorldPosition();
}

public interface IPosition<TSelf> : IPosition
    where TSelf : IPosition<TSelf>
{
    IEnumerable<TSelf> GenerateTilePositions(TSelf size);
}