namespace LP.GameModes;

/// <summary>
/// The position in the game world, starting on the top left. Increasing X moves to the right, increasing Y to the bottom.
/// e.g. the point (x=1.0 | y=2.5) is one tile to the right and two and a half tiles down.
/// Note that WorldPosition (x=1.0|y=2.0) is roughly equal to TilePosition (x=1|y=2)
/// </summary>
/// <param name="X"></param>
/// <param name="Y"></param>
public record struct WorldPosition(float X, float Y) : IPosition
{
    public static WorldPosition operator +(WorldPosition a, WorldPosition b)
    {
        return new WorldPosition(a.X + b.X, a.Y + b.Y);
    }
    
    public IEnumerable<IPosition> GenerateTilePositions(IPosition size)
    {
        var max = this + size.ToWorldPosition();
        for (var x = X; x <= max.X; x++)
        {
            for (var y = Y; y <= max.Y; y++)
            {
                yield return new WorldPosition(x, y);
            }
        }
    }
    
    public TilePosition ToTilePosition()
    {
        var x = (int) Math.Round(X);
        var y = (int) Math.Round(Y);
        return new TilePosition(x, y);
    }
    
    public WorldPosition ToWorldPosition() => this;
}