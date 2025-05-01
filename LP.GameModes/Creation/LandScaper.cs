using LP.Utils;

namespace LP.GameModes.Creation;

public class LandScaper<TBoard, TConstructionInfo>
    where TBoard : AbstractBoard<TConstructionInfo>, new() {

    private Random _random;

    private (int X, int Y) _topLeft = (-1, -1);
    private (int X, int Y) _bottomRight = (-1, -1);

    public TBoard Create(LandScaperConfig config) {
        _random = new Random(config.Seed.GetHashCode());
        (var biomes, _topLeft, _bottomRight) = CreateBiomes(config);

        return new TBoard {
            Biomes = biomes,
        };
    }

    private (IDictionary<(int X, int Y), Biome>, (int X, int Y), (int X, int Y)) CreateBiomes(LandScaperConfig config) {
        (var biomes, _topLeft, _bottomRight) = CreateBoardWithBaseBiome(config);
        var borders = CreatePartBorders(config);

        return (biomes, _topLeft, _bottomRight);
    }

    private static (IDictionary<(int X, int Y), Biome>, (int X, int Y), (int X, int Y)) CreateBoardWithBaseBiome(LandScaperConfig config) {
        var biomes = new Dictionary<(int X, int Y), Biome>();
        var half = config.WidthInTiles / 2;
        for (var x = 0; x < config.WidthInTiles; x++) {
            for (var y = 0; y < config.HeightInTiles; y++) {
                biomes.Add((x - half, y), config.BaseBiome);
            }
        }

        return (biomes, (-half, 0), (config.WidthInTiles - half, config.HeightInTiles - 1));
    }

    private static dynamic CreatePartBorders(LandScaperConfig config) {
        const int topY = 0;
        var cliffTopY = config.AirOnTop;

        var biomesHeight = config.HeightInTiles - config.AirOnTop;
        var sumOfQuotas = config.PartOfBoardQuotas.Values.Sum();
        var seaSideTopY = cliffTopY + config.PartOfBoardQuotas.GetOrDefault(PartOfBoard.Cliff) / sumOfQuotas * biomesHeight;
        var waterTopY = seaSideTopY + config.PartOfBoardQuotas.GetOrDefault(PartOfBoard.SeaSide) / sumOfQuotas * biomesHeight;

        return new {
            TopY = topY,
            CliffTopY = cliffTopY,
            SeaSideTopY = (int) Math.Round(seaSideTopY),
            WaterTopY = (int) Math.Round(waterTopY),
        };
    }
}