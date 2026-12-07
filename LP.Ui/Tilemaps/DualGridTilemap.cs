using System.Drawing;
using LP.GameModes;

namespace LP.Ui.Tilemaps;

/// <summary>
/// This class reads from a board and transforms the tile to the dual tile's rectangle, so the graphics interface can snip the correct tile from the tilemap.
/// </summary>
/// <param name="board"></param>
public class DualGridTilemap(IBoard board)
{
    public const int TilesPerWidth = 4; 
    public const int TilesPerHeight = 6;
    /// <summary>
    /// These are the x|y offsets of the neighboring tiles from placement to display tile.
    /// </summary>
    private static readonly TilePosition NeighborTopRight = new(1, 0);
    private static readonly TilePosition NeighborTopLeft = new(0, 0);
    private static readonly TilePosition NeighborBottomLeft = new(0, 1);
    private static readonly TilePosition NeighborBottomRight = new(1, 1);

    /// <summary>
    /// Maps the neighbors to the index of the tile that shows the correct image. The tilemap looks like this:
    /// <code>
    /// ┌───────┬───────┬───────┬───────┐
    /// │  0 ▄░ │  1 ░█ │  2 █▄ │  3 ▄▄ │
    /// ├───────┼───────┼───────┼───────┤
    /// │  4 ▀▄ │  5 ▄█ │  6 ██ │  7 █▀ │
    /// ├───────┼───────┼───────┼───────┤
    /// │  8 ░▀ │  9 ▀▀ │ 10 ▀█ │ 11 █░ │
    /// ├───────┼───────┼───────┼───────┤
    /// │ 12 ░░ │ 13 ░▄ │ 14 ▄▀ │ 15 ▀░ │
    /// └───────┴───────┴───────┴───────┘
    /// </code>
    ///
    /// To access the bools, part the tile in 4 parts like this:
    /// +--------+                                               +-----+
    /// | TL TR  |    => e.g.  true true false false =>          | X X | 
    /// | BL BR  |                                               |     |
    /// +--------+                                               +-----+
    /// </summary>
    internal static readonly Dictionary<(bool TopLeft, bool TopRight, bool BottomRight, bool BottomLeft), int>
        NeighborsToTile = new()
        {
            { (false, false, false, true), 0 }, // bottom left only
            { (false, true, true, false), 1 }, // right side
            { (true, false, true, true), 2 }, // all except top right
            { (false, false, true, true), 3 }, // bottom side
            { (true, false, true, false), 4 }, // diagonal top left to bottom right 
            { (false, true, true, true), 5 }, // all except top left
            { (true, true, true, true), 6 }, // all
            { (true, true, false, true), 7 }, // all except bottom right
            { (false, true, false, false), 8 }, // top right only
            { (true, true, false, false), 9 }, // top side
            { (true, true, true, false), 10 }, // all except bottom left
            { (true, false, false, true), 11 }, // left side
            { (false, false, false, false), 12 }, // none
            { (false, false, true, false), 13 }, // bottom right
            { (false, true, false, true), 14 }, // diagonal top right to bottom left 
            { (true, false, false, false), 15 }, // top left
        };

    public bool ReturnNullForEmpty { get; set; }

    public Rectangle CalculateTileKindRectangle(TileKind kind, int textureWidth, int textureHeight)
    {
        var spriteWidth = textureWidth / TilesPerWidth;
        var spriteHeight = textureHeight / TilesPerHeight;
        
        switch (kind.Ordinal)
        {
            // WoodenSpot
            case 1: return new Rectangle(0, 4 *  spriteHeight, spriteWidth, spriteHeight);
            // RockySpot
            case 2: return new Rectangle(spriteWidth, 4 *  spriteHeight, spriteWidth, spriteHeight);
            // nothing and unknown
            default:
            return new Rectangle(0, 3 *  spriteHeight, spriteWidth, spriteHeight);
        }
    }

    /// <summary>
    /// Calculates the position of the specific tile sprite position on the tilemap. X and Y start top left and
    /// increment towards down right.
    /// </summary>
    /// <param name="tilePosition"></param>
    /// <param name="biomeId"></param>
    /// <param name="textureWidth"></param>
    /// <param name="textureHeight"></param>
    /// <returns></returns>
    public Rectangle? CalculateSpriteRectangle(TilePosition tilePosition, string biomeId, int textureWidth, int textureHeight)
    {
        var tileIndex = CalculateTileIndex(tilePosition, biomeId);

        if (tileIndex is null) return null;
        
        var spriteWidth = textureWidth / TilesPerWidth;
        var spriteHeight = textureHeight / TilesPerHeight;

        return new Rectangle(
            (tileIndex.Value % TilesPerWidth) * spriteWidth,
            tileIndex.Value / TilesPerWidth * spriteHeight,
            spriteWidth,
            spriteHeight);
    }

    /// <summary>
    /// Calculates the index of the tile kind from our own dual grid implementation.
    /// </summary>
    /// <param name="position"></param>
    /// <param name="biomeId"></param>
    /// <returns></returns>
    public int? CalculateTileIndex(TilePosition position, string biomeId)
    {
        var topLeft = HasTileFor(position + NeighborTopLeft, biomeId);
        var topRight = HasTileFor(position + NeighborTopRight, biomeId);
        var botRight = HasTileFor(position + NeighborBottomRight, biomeId);
        var botLeft = HasTileFor(position + NeighborBottomLeft, biomeId);

        if (ReturnNullForEmpty && !topLeft && !topRight && !botRight && !botLeft)
        {
            return null;
        }
        var neighbors = (topLeft, topRight, botRight, botLeft);
        return NeighborsToTile[neighbors];
    }

    private bool HasTileFor(TilePosition position, string biomeId)
    {
        var biome = board.GetBiome(position.X, position.Y);
        return biome.Id == biomeId;
    }
}