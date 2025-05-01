using LP.GameModes.Creation;

namespace LP.GameModes.Tests.Creation;

public abstract class LandScaperTest<TBoard, TConstructionInfo>
    where TBoard : AbstractBoard<TConstructionInfo>, new() {
    private static readonly string Seed = Guid.NewGuid().ToString();

    private Random _random;

    [SetUp]
    public void SetUp() {
        Console.WriteLine($"[{GetType().Name}] Seed = {Seed}");
        _random = new Random(Seed.GetHashCode());
    }

    [Test]
    public void Width() {
        var width = _random.Next(10, 100);
        var landScaper = new LandScaper<TBoard, TConstructionInfo>();
        var result = landScaper.Create(BasicConfig() with {
            WidthInTiles = width,
        });

        var statistics = new BoardStatistics<TConstructionInfo>(result);
        Assert.That(statistics.Width, Is.EqualTo(width));
    }

    private static LandScaperConfig BasicConfig() {
        return new LandScaperConfig {
            Border = 0,
            Seed = Seed,
            AirOnTop = 0,
        };
    }

    [Test]
    public void Height() {
        var height = _random.Next(10, 100);
        var landScaper = new LandScaper<TBoard, TConstructionInfo>();
        var result = landScaper.Create(BasicConfig() with {
            HeightInTiles = height,
        });

        var statistics = new BoardStatistics<TConstructionInfo>(result);
        Assert.That(statistics.Height, Is.EqualTo(height));
    }


    [Test]
    public void ThreePartsOfBoard() {
        var landScaper = new LandScaper<TBoard, TConstructionInfo>();
        var config = BasicConfig() with {
            WidthInTiles = 10,
            HeightInTiles = 3,
        };

        var result = landScaper.Create(config);

        var statistics = new BoardStatistics<TConstructionInfo>(result);
        var partOfBoards = new[] {
            PartOfBoard.Cliff, PartOfBoard.SeaSide, PartOfBoard.Water,
        };

        // each of the three lines on the board should only contain the biomes of one part
        Assert.Multiple(() => {
            for (var part = 0; part < partOfBoards.Length; part++) {
                var partOfBoard = partOfBoards[part];
                for (var x = statistics.MinX; x <= statistics.MaxX; x++) {
                    var biome = result.GetBiome(x, part);
                    Assert.That(biome,
                        Is.AnyOf(partOfBoard.Biomes.OfType<object>().ToArray()),
                        () =>
                            $"Tile ({x}|{part}) is of the wrong biome: actual={biome.Id}, expected one of {string.Join(", ", partOfBoard.Biomes.Select(b => b.Id))}");
                }
            }
        });
    }
}