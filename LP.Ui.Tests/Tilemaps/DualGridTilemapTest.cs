using System.Drawing;
using LP.GameModes;
using LP.GameModes.Classic;
using LP.Ui.Tilemaps;

namespace LP.Ui.Tests.Tilemaps;

public class DualGridTilemapTest {
    [Test]
    public void TestNeighborsToTileIndex0() => TestCalculateTileIndex("\u2584\u2591", 0);
    [Test]
    public void TestNeighborsToTileIndex1() => TestCalculateTileIndex("\u2591\u2588", 1);
    [Test]
    public void TestNeighborsToTileIndex2() => TestCalculateTileIndex("\u2588\u2584", 2);
    [Test]
    public void TestNeighborsToTileIndex3() => TestCalculateTileIndex("\u2584\u2584", 3);
    [Test]
    public void TestNeighborsToTileIndex4() => TestCalculateTileIndex("\u2580\u2584", 4);
    [Test]
    public void TestNeighborsToTileIndex5() => TestCalculateTileIndex("\u2584\u2588", 5);
    [Test]
    public void TestNeighborsToTileIndex6() => TestCalculateTileIndex("\u2588\u2588", 6);
    [Test]
    public void TestNeighborsToTileIndex7() => TestCalculateTileIndex("\u2588\u2580", 7);
    [Test]
    public void TestNeighborsToTileIndex8() => TestCalculateTileIndex("\u2591\u2580", 8);
    [Test]
    public void TestNeighborsToTileIndex9() => TestCalculateTileIndex("\u2580\u2580", 9);
    [Test]
    public void TestNeighborsToTileIndex10() => TestCalculateTileIndex("\u2580\u2588", 10);
    [Test]
    public void TestNeighborsToTileIndex11() => TestCalculateTileIndex("\u2588\u2591", 11);
    [Test]
    public void TestNeighborsToTileIndex12() => TestCalculateTileIndex("\u2591\u2591", 12);
    [Test]
    public void TestNeighborsToTileIndex13() => TestCalculateTileIndex("\u2591\u2584", 13);
    [Test]
    public void TestNeighborsToTileIndex14() => TestCalculateTileIndex("\u2584\u2580", 14);
    [Test]
    public void TestNeighborsToTileIndex15() => TestCalculateTileIndex("\u2580\u2591", 15);

    // Overview index => four parts of tile
    // ┌───────┬───────┬───────┬───────┐
    // │  0 ▄░ │  1 ░█ │  2 █▄ │  3 ▄▄ │
    // ├───────┼───────┼───────┼───────┤
    // │  4 ▀▄ │  5 ▄█ │  6 ██ │  7 █▀ │
    // ├───────┼───────┼───────┼───────┤
    // │  8 ░▀ │  9 ▀▀ │ 10 ▀█ │ 11 █░ │
    // ├───────┼───────┼───────┼───────┤
    // │ 12 ░░ │ 13 ░▄ │ 14 ▄▀ │ 15 ▀░ │
    // └───────┴───────┴───────┴───────┘
    private void TestCalculateTileIndex(string tile, int expectedIndex)
    {
        var board = CreateBoard(tile);
        var tilemap = new DualGridTilemap(board);
        var actualIndex = tilemap.CalculateTileIndex(new TilePosition(0, 0), Biome.Grassy.Id);
        Assert.That(actualIndex, Is.EqualTo(expectedIndex));
    }
    
    [Test]
    public void TestNeighborsToTileIndexNull() {
        var board = CreateBoard("\u2591\u2591");
        var tilemap = new DualGridTilemap(board)
        {
            ReturnNullForEmpty = true,
        };
        var actualIndex = tilemap.CalculateTileIndex(new TilePosition(0, 0), Biome.Grassy.Id);
        Assert.That(actualIndex, Is.Null);
    }
    
    private static IBoard CreateBoard(string tile)
    {
        var biomes = new Dictionary<TilePosition, Biome>();
        AddTwoRows(biomes, tile[0], 0); 
        AddTwoRows(biomes, tile[1], 1);
        
        return new ClassicBoard
        {
            Biomes = biomes,
        };
    }

    private static void AddTwoRows(Dictionary<TilePosition, Biome> biomes, char tile, int x)
    {
        var (top, bottom) = TileToBools(tile);
        biomes.Add(new TilePosition(x, 0), top ? Biome.Grassy : Biome.Air);
        biomes.Add(new TilePosition(x, 1), bottom ? Biome.Grassy : Biome.Air);
    }

    private static (bool, bool) TileToBools(char tile) {
        switch (tile) {
            case '\u2588': // █ (complete block)
                return (true, true);
            case '\u2580': // ▀ (half block top)
                return (true, false);
            case '\u2584': // ▄ (half block bottom)
                return (false, true);
            case '\u2591': // ░  (no block)
                return (false, false);
            default: {
                Assert.Fail("Invalid tile!");
                throw new Exception("Invalid tile!");
            }
        }
    }
    
    // -----------------------------------------------------------------------------------------------------------------
    // Second part of the calculation
    // -----------------------------------------------------------------------------------------------------------------
    
    private const int TileWidth = 10; 
    private const int TileHeight = 100;
    
    [Test]
    public void TestTileRect0() => TestCalculateSpriteRectangle("\u2584\u2591", new Rectangle(0 * TileWidth, 0 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect1() => TestCalculateSpriteRectangle("\u2591\u2588", new Rectangle(1 * TileWidth, 0 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect2() => TestCalculateSpriteRectangle("\u2588\u2584", new Rectangle(2 * TileWidth, 0 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect3() => TestCalculateSpriteRectangle("\u2584\u2584", new Rectangle(3 * TileWidth, 0 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect4() => TestCalculateSpriteRectangle("\u2580\u2584", new Rectangle(0 * TileWidth, 1 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect5() => TestCalculateSpriteRectangle("\u2584\u2588", new Rectangle(1 * TileWidth, 1 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect6() => TestCalculateSpriteRectangle("\u2588\u2588", new Rectangle(2 * TileWidth, 1 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect7() => TestCalculateSpriteRectangle("\u2588\u2580", new Rectangle(3 * TileWidth, 1 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect8() => TestCalculateSpriteRectangle("\u2591\u2580", new Rectangle(0 * TileWidth, 2 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect9() => TestCalculateSpriteRectangle("\u2580\u2580", new Rectangle(1 * TileWidth, 2 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect10() => TestCalculateSpriteRectangle("\u2580\u2588", new Rectangle(2 * TileWidth, 2 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect11() => TestCalculateSpriteRectangle("\u2588\u2591", new Rectangle(3 * TileWidth, 2 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect12() => TestCalculateSpriteRectangle("\u2591\u2591", new Rectangle(0 * TileWidth, 3 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect13() => TestCalculateSpriteRectangle("\u2591\u2584", new Rectangle(1 * TileWidth, 3 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect14() => TestCalculateSpriteRectangle("\u2584\u2580", new Rectangle(2 * TileWidth, 3 * TileHeight, TileWidth, TileHeight));
    [Test]
    public void TestTileRect15() => TestCalculateSpriteRectangle("\u2580\u2591", new Rectangle(3 * TileWidth, 3 * TileHeight, TileWidth, TileHeight));

    // Overview of index => coordinates 
    // ┌────────┬────────┬────────┬────────┐
    // │  0 0|0 │  1 1|0 │  2 2|0 │  3 3|0 │
    // ├────────┼────────┼────────┼────────┤
    // │  4 0|1 │  5 1|1 │  6 2|1 │  7 3|1 │
    // ├────────┼────────┼────────┼────────┤
    // │  8 0|2 │  9 1|2 │ 10 2|2 │ 11 3|2 │
    // ├────────┼────────┼────────┼────────┤
    // │ 12 0|3 │ 13 1|3 │ 14 2|3 │ 15 3|3 │
    // └────────┴────────┴────────┴────────┘
    private static void TestCalculateSpriteRectangle(string tile, Rectangle expectedRect) {
        var board = CreateBoard(tile);
        var tilemap = new DualGridTilemap(board);
        var actualRect = tilemap.CalculateSpriteRectangle(
            new TilePosition(0, 0), 
            Biome.Grassy.Id,
            DualGridTilemap.TilesPerWidth * TileWidth, 
            DualGridTilemap.TilesPerHeight * TileHeight);
        Assert.That(actualRect, Is.EqualTo(expectedRect));
    }
    
    [Test]
    public void TestTileRectNull() {
        var board = CreateBoard("\u2591\u2591");
        var tilemap = new DualGridTilemap(board)
        {
            ReturnNullForEmpty = true,
        };
        var actualRect = tilemap.CalculateSpriteRectangle(
            new TilePosition(0, 0), 
            Biome.Grassy.Id,
            DualGridTilemap.TilesPerWidth * TileWidth, 
            DualGridTilemap.TilesPerHeight * TileHeight);
        Assert.That(actualRect, Is.Null);
    }
    
    [Test]
    [TestCase("woody-spot", 0, 4 * TileHeight)]
    [TestCase("rocky-spot", TileWidth, 4 * TileHeight)]
    [TestCase("nothing", 0, 3 * TileHeight)]
    public void TestTileKindRect(string tileId, int x, int y) {
        var tileKind = TileKind.All.Single(k => k.Id == tileId);
        var board = CreateTileKindBoard("██", tileKind);
        var tilemap = new DualGridTilemap(board);
        var actualRect = tilemap.CalculateTileKindRectangle(
            tileKind,
            DualGridTilemap.TilesPerWidth * TileWidth, 
            DualGridTilemap.TilesPerHeight * TileHeight);
        Assert.That(actualRect, Is.EqualTo(new Rectangle(x, y, TileWidth, TileHeight)));
    }
    
    private static IBoard CreateTileKindBoard(string tile, TileKind tileKind)
    {
        var biomes = new Dictionary<TilePosition, Biome>();
        AddTwoRows(biomes, '█', 0); 
        AddTwoRows(biomes, '█', 1);
        
        var kinds = new Dictionary<TilePosition, TileKind>();
        AddTwoKindRows(kinds, tile[0], tileKind, 0); 
        AddTwoKindRows(kinds, tile[1], tileKind, 1);
        
        return new ClassicBoard
        {
            Biomes = biomes,
            TileKinds = kinds,
        };
    }
    
    private static void AddTwoKindRows(Dictionary<TilePosition, TileKind> biomes, char tile, TileKind tileKind, int x)
    {
        var (top, bottom) = TileToBools(tile);
        biomes.Add(new TilePosition(x, 0), top ? tileKind : TileKind.Nothing);
        biomes.Add(new TilePosition(x, 1), bottom ? tileKind : TileKind.Nothing);
    }

    [Test]
    public void TestTileKindRectUnknown() {
        var tileKind = TileKind.Nothing;
        var board = CreateTileKindBoard("██", tileKind);
        var tilemap = new DualGridTilemap(board);
        var actualRect = tilemap.CalculateTileKindRectangle(
            tileKind,
            DualGridTilemap.TilesPerWidth * TileWidth, 
            DualGridTilemap.TilesPerHeight * TileHeight);
        Assert.That(actualRect, Is.EqualTo(new Rectangle(0, 3 * TileHeight, TileWidth, TileHeight)));
    }
}