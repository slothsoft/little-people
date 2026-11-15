namespace LP.Ui.Tilemaps;

public record struct TilePosition(int X, int Y)
{
    public static TilePosition operator +(TilePosition a, TilePosition b)
    {
        return new TilePosition(a.X + b.X, a.Y + b.Y);
    }
}