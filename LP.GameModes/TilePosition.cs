namespace LP.GameModes;

/// <summary>
/// The position in the game world, starting on the top left. Increasing X moves to the right, increasing Y to the bottom.
/// e.g. the point (x=1 | y=2) is one tile to the right and two tiles down.
/// Note that TilePosition (x=1|y=2) is roughly equal to WorldPosition (x=1.0|y=2.0) 
/// </summary>
/// <param name="X"></param>
/// <param name="Y"></param>
public record struct TilePosition(int X, int Y) : IPosition {
    
    public static TilePosition operator +(TilePosition a, TilePosition b)
    {
        return new TilePosition(a.X + b.X, a.Y + b.Y);
    }
    
    public static TilePosition operator -(TilePosition a, TilePosition b)
    {
        return new TilePosition(a.X - b.X, a.Y - b.Y);
    }
    
    public static TilePosition operator *(TilePosition a, int multiplyBy)
    {
        return new TilePosition(a.X * multiplyBy, a.Y * multiplyBy);
    }

    public static TilePosition operator /(TilePosition a, int divideBy)
    {
        return new TilePosition(a.X / divideBy, a.Y / divideBy);
    }

    public IEnumerable<IPosition> GenerateTilePositions(IPosition size)
    {
        var max = this + size.ToTilePosition();
        for (var x = X; x <= max.X; x++)
        {
            for (var y = Y; y <= max.Y; y++)
            {
                yield return new TilePosition(x, y);
            }
        }
    }

    public TilePosition ToTilePosition() => this;
    public WorldPosition ToWorldPosition() => new(X, Y);
}