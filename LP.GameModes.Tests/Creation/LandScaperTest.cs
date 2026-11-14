using LP.Constructions.Registry;
using LP.GameModes.Creation;
using NUnit.Framework.Constraints;
using static LP.GameModes.Creation.PartOfBoard;

namespace LP.GameModes.Tests.Creation;

public abstract class LandScaperTest<TBoard, TConstructionInfo>
    where TBoard : AbstractBoard<TConstructionInfo>, new() {
    private static readonly string Seed = Guid.NewGuid().ToString();

    private static readonly Biome BiomeCliffDummy = new(nameof(BiomeCliffDummy).PascalCaseToKebabCase(), 7);
    private static readonly Biome BiomeSeaSideDummy = new(nameof(BiomeSeaSideDummy).PascalCaseToKebabCase(), 8);
    private static readonly Biome BiomeWaterDummy = new(nameof(BiomeWaterDummy).PascalCaseToKebabCase(), 9);

    private static readonly PartOfBoard PartCliff = new(nameof(PartCliff).PascalCaseToKebabCase(), 150, Biome.Rocky, BiomeCliffDummy);
    private static readonly PartOfBoard PartSeaSide = new(nameof(PartSeaSide).PascalCaseToKebabCase(), 250, Biome.Grassy, BiomeSeaSideDummy);
    private static readonly PartOfBoard PartWater = new(nameof(PartWater).PascalCaseToKebabCase(), 350, Biome.Violett, BiomeWaterDummy);

    protected static readonly Func<LandScaperConfig?, (TBoard Board, BoardStatistics<TConstructionInfo> Statistics)> V0_2_0 = config => {
        var landScaper = new LandScaper_V0_2_0<TBoard, TConstructionInfo>();
        var board = landScaper.Create(config ?? BasicConfig());

        Console.WriteLine("BOARD:\n======\n" + board.Stringify());

        return (board, new BoardStatistics<TConstructionInfo>(board));
    };

    private readonly Func<LandScaperConfig?, (TBoard Board, BoardStatistics<TConstructionInfo> Statistics)> _boardGenerator;
    private Random _random;

    protected LandScaperTest(Func<LandScaperConfig?, (TBoard Board, BoardStatistics<TConstructionInfo> Statistics)>? boardGenerator = null) {
        _boardGenerator = boardGenerator ?? V0_2_0;
    }

    [SetUp]
    public void SetUp() {
        Console.WriteLine($"[{GetType().Name}] Seed = {Seed}");
        _random = new Random(Seed.GetHashCode());
    }

    [Test]
    public void Width() {
        var width = _random.Next(10, 100);
        var statistics = CreateBoardStatistics(BasicConfig() with {
            WidthInTiles = width,
        });

        Assert.That(statistics.Width, Is.EqualTo(width));
    }

    [Test]
    public void MinWidth() {
        var statistics = CreateBoardStatistics(BasicConfig() with {
            WidthInTiles = 1,
        });

        Assert.That(statistics.Width, Is.EqualTo(1));
    }

    private BoardStatistics<TConstructionInfo> CreateBoardStatistics(LandScaperConfig config) {
        return CreateBoardAndStatistics(config).Statistics;
    }

    private (TBoard Board, BoardStatistics<TConstructionInfo> Statistics) CreateBoardAndStatistics(LandScaperConfig? config) {
        return _boardGenerator(config);
    }

    private static LandScaperConfig BasicConfig() {
        return new LandScaperConfig {
            Border = 0,
            Seed = Seed,
            AirOnTop = 0,
            PartOfBoardQuotas = new Dictionary<PartOfBoard, float> {
                {AirOnTop, 0f},
                {PartCliff, 1f},
                {PartSeaSide, 1f},
                {PartWater, 1f},
            },
        };
    }

    [Test]
    public void Height() {
        var height = _random.Next(10, 100);
        var statistics = CreateBoardStatistics(BasicConfig() with {
            HeightInTiles = height,
        });

        Assert.That(statistics.Height, Is.EqualTo(height));
    }

    [Test]
    public void MinHeight() {
        var statistics = CreateBoardStatistics(BasicConfig() with {
            HeightInTiles = 1,
        });

        Assert.That(statistics.Height, Is.EqualTo(1));
    }

    [Test]
    public void MinHeightIsNotAiry() {
        // bugfix
        var (board, statistics) = CreateBoardAndStatistics(BasicConfig() with {
            HeightInTiles = 2,
        });

        // Assert.That(statistics.Height, Is.EqualTo(1));
        Assert.Multiple(() => {
            for (var x = statistics.MinX; x <= statistics.MaxX; x++) {
                Assert.That(board.GetBiome(x, statistics.MinY), Is.Not.EqualTo(Biome.Air), () => $"{x}|{statistics.MinY} is air (but shouldn't be)!");
            }
        });
    }

    [Test]
    public void MinHeightIsSometimesAiry() {
        // bugfix
        var (board, statistics) = CreateBoardAndStatistics(BasicConfig() with {
            HeightInTiles = 1,
            AirOnTop = 1,
        });

        Assert.That(statistics.Height, Is.EqualTo(1));
        Assert.Multiple(() => {
            for (var x = statistics.MinX; x <= statistics.MaxX; x++) {
                Assert.That(board.GetBiome(x, statistics.MinY), Is.EqualTo(Biome.Air), () => $"{x}|{statistics.MinY} is not air!");
            }
        });
    }

    [Test]
    public void HeightOfTwoWorks() {
        // bugfix
        var statistics = CreateBoardStatistics(BasicConfig() with {
            HeightInTiles = 2,
        });

        Assert.That(statistics.Height, Is.EqualTo(2));
    }

    [Test]
    public void MinSize() {
        var statistics = CreateBoardStatistics(BasicConfig() with {
            WidthInTiles = 1,
            HeightInTiles = 1,
        });

        Assert.That(statistics.Width, Is.EqualTo(1));
        Assert.That(statistics.Height, Is.EqualTo(1));
    }

    [Test]
    public void ThreePartsOfBoard() {
        var borderBiome = Biome.Border;
        var (board, statistics) = CreateBoardAndStatistics(BasicConfig() with {
            WidthInTiles = 10,
            HeightInTiles = 300,
            BorderBiome = borderBiome,
        });

        var partOfBoards = new[] {
            PartCliff, PartSeaSide, PartWater,
        };

        // each part is 100 tiles high but only 10 width - if we check the middle of each part, they should only be of the specific biomes
        Assert.Multiple(() => {
            for (var part = 0; part < partOfBoards.Length; part++) {
                var partOfBoard = partOfBoards[part];
                var middleOfPartY = 50 + part * 100;
                AssertHorizontalLineOfPart(board, statistics, partOfBoard, borderBiome, middleOfPartY);
            }
        });
    }

    private static void AssertHorizontalLineOfPart(TBoard board, BoardStatistics<TConstructionInfo> statistics, PartOfBoard partOfBoard, Biome borderBiome,
        int y) {
        var partBiomes = partOfBoard.Biomes.Concat([borderBiome]).ToArray();
        for (var x = statistics.MinX; x <= statistics.MaxX; x++) {
            var biome = board.GetBiome(x, y);

            Assert.That(biome,
                Is.AnyOf(partBiomes.OfType<object>().ToArray()),
                () =>
                    $"Tile ({x}|{y}) is of the wrong biome: actual={biome.Id}, expected one of {string.Join(", ", partBiomes.Select(b => b.Id))}");
        }
    }

    [Test]
    public void FourPartsOfBoard() {
        var borderBiome = Biome.Border;
        var (board, statistics) = CreateBoardAndStatistics(BasicConfig() with {
            AirOnTop = 100,
            WidthInTiles = 10,
            HeightInTiles = 400,
            BorderBiome = borderBiome,
        });

        var partOfBoards = new[] {
            AirOnTop, PartCliff, PartSeaSide, PartWater,
        };

        // each part is 100 tiles high but only 10 wide - if we check the middle of each part, they should only be of the specific biomes
        Assert.Multiple(() => {
            for (var part = 0; part < partOfBoards.Length; part++) {
                var partOfBoard = partOfBoards[part];
                var middleOfPartY = 50 + part * 100;
                AssertHorizontalLineOfPart(board, statistics, partOfBoard, borderBiome, middleOfPartY);
            }
        });
    }

    [Test]
    [TestCaseSource(nameof(CreateActualCoordinatesData))]
    public void CalculateActualCoordinates(int current, int next, int[] expected) {
        var actual = LandScaper_V0_2_0<TBoard, TConstructionInfo>.CalculateActualCoordinates(current, next);
        Assert.That(actual.ToArray(), Is.EqualTo(expected));
    }

    private static IEnumerable<TestCaseData> CreateActualCoordinatesData() {
        yield return new TestCaseData(5, 5, (int[]) [5]);

        yield return new TestCaseData(5, 4, (int[]) [4]);
        yield return new TestCaseData(5, 6, (int[]) [6]);

        yield return new TestCaseData(5, 3, (int[]) [3, 4]);
        yield return new TestCaseData(5, 7, (int[]) [6, 7]);

        yield return new TestCaseData(5, 2, (int[]) [2, 3, 4]);
        yield return new TestCaseData(5, 8, (int[]) [6, 7, 8]);

        yield return new TestCaseData(5, 1, (int[]) [1, 2, 3, 4]);
        yield return new TestCaseData(5, 9, (int[]) [6, 7, 8, 9]);
    }

    [Test]
    public void SingleBiomeBoard() {
        var biome = Biome.Violett;
        var config = SingleBiomeConfig(biome) with {
            WidthInTiles = 100,
            HeightInTiles = 50,
            BiomeWidth = 200,
            BiomeHeight = 100,
        };

        var board = CreateBoard(config);

        // this board can only have a single biome per field
        Assert.Multiple(() => {
            foreach (var point in board.FindPresentBiomeData()) {
                Assert.That(board.GetBiome(point.X, point.Y), Is.EqualTo(biome), () => $"Wrong biome for ({point.X}, {point.Y})");
            }
        });
    }

    private static LandScaperConfig SingleBiomeConfig(Biome biome) {
        var singleBiomePart = new PartOfBoard(Seed.PascalCaseToKebabCase(), 0, biome);
        return BasicConfig() with {
            PartOfBoardQuotas = new Dictionary<PartOfBoard, float> {
                {singleBiomePart, 1f},
            },
        };
    }

    private TBoard CreateBoard(LandScaperConfig? config) {
        return CreateBoardAndStatistics(config).Board;
    }

    [Test]
    public void SimplifyBoard() {
        var biome = Biome.Violett;
        var config = SingleBiomeConfig(biome) with {
            WidthInTiles = 100,
            HeightInTiles = 50,
            BiomeWidth = 10,
            BiomeHeight = 5,
        };

        var unsimplified = CreateBoard(config with {
            SimplifyAfter = false,
        });

        var board = CreateBoard(config);

        // this board in its raw form has lines all over the place - these should get simplified
        Assert.Multiple(() => {
            var unsimplifiedBorders = unsimplified.Biomes.Count(kv => kv.Value.Equals(Biome.Border));
            var simplifiedBorders = board.Biomes.Count(kv => kv.Value.Equals(Biome.Border));

            // we should have less than 30%  of the borders now
            Assert.That(simplifiedBorders,
                Is.LessThan(unsimplifiedBorders * 0.30),
                () => $"unsimplified = {unsimplifiedBorders}, simplified = {simplifiedBorders}");
        });
    }

    [Test]
    public void BorderHorizontal() {
        var width = _random.Next(1, 10);
        var border = _random.Next(1, 5);

        var (board, statistics) = CreateBoardAndStatistics(BasicConfig() with {
            WidthInTiles = width,
            HeightInTiles = width,
            Border = border,
        });

        var y = width / 2;
        var additionalInfo = $"width = {width}, border = {border}";

        Assert.Multiple(() => {
            Assert.That(statistics.Width, Is.EqualTo(width + 2 * border), () => additionalInfo);
            // left
            AssertHorizontalLine(board, statistics.MinX, border, y, Is.EqualTo(Biome.Border), additionalInfo);
            // right
            AssertHorizontalLine(board, statistics.MaxX - border + 1, border, y, Is.EqualTo(Biome.Border), additionalInfo);
        });
    }

    private static void AssertHorizontalLine(IBoard board, int startX, int length, int y, IResolveConstraint constraint, string additionalInfo) {
        for (var x = startX; x < startX + length; x++) {
            Assert.That(board.GetBiome(x, y), constraint, () => $"x = {x}, y = {y}, {additionalInfo}");
        }
    }

    [Test]
    public void BorderVertical() {
        var height = _random.Next(1, 10);
        var border = _random.Next(1, 5);

        var (board, statistics) = CreateBoardAndStatistics(BasicConfig() with {
            HeightInTiles = height,
            WidthInTiles = height,
            Border = border,
        });

        const int x = 0;
        var additionalInfo = $"height = {height}, border = {border}";

        Assert.Multiple(() => {
            Assert.That(statistics.Height, Is.EqualTo(height + 2 * border), () => additionalInfo);
            // top
            AssertVerticalLine(board, x, statistics.MinY, border, Is.EqualTo(Biome.Border), additionalInfo);
            // bottom
            AssertVerticalLine(board, x, statistics.MaxY - border + 1, border, Is.EqualTo(Biome.Border), additionalInfo);
        });
    }

    private static void AssertVerticalLine(IBoard board, int x, int startY, int length, IResolveConstraint constraint, string additionalInfo) {
        for (var y = startY; y < startY + length; y++) {
            Assert.That(board.GetBiome(x, y), constraint, () => $"x = {x}, y = {y}, {additionalInfo}");
        }
    }
}