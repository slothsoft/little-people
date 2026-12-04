using LP.Utils;

namespace LP.GameModes.Creation;

/// <summary>
/// Created in Milestone 0.2.0
/// </summary>
public class LandScaper_V0_2_0 : ILandScaper
{
    private static readonly Random DefaultRandom = new();

    private Random _random = DefaultRandom;

    private TilePosition _topLeft = new(-1, -1);
    private TilePosition _bottomRight = new(-1, -1);

    public BoardData CreateBiomeMap(LandScaperConfig config) {
        _random = new Random(config.Seed.GetHashCode());
        var biomes = CreateBiomes(config);
        var tileKinds = CreateSpecialTileKinds(config, biomes);
        return new BoardData(biomes, tileKinds);
    }

    private IDictionary<TilePosition, Biome> CreateBiomes(LandScaperConfig config) {
        // create an "airy" (haha) board to work on
        (var biomes, _topLeft, _bottomRight) = CreateBoardWithBaseBiome(config);

        // create horizontal and vertical Gaußian lines to create a kinda wonky chess board pattern that will get painted in later
        CreateGaußianLines(biomes, new TilePosition(0, config.BiomeHeight), config.BorderBiome); // horizontal 
        CreateGaußianLines(biomes, new TilePosition(config.BiomeWidth, 0), config.BorderBiome); // vertical

        // this Gaußian line is the upper border
        if (config.AirOnTop > 0 && config.AirOnTop < config.HeightInTiles) {
            CreateGaußianLine(
                biomes,
                new TilePosition(0, config.AirOnTop),
                (c => c + 1, c => GaußianLineFunction(c, 0.5)),
                _bottomRight,
                config.BorderBiome);
        }

        // now paint in the wonky chess board fields
        FillAiryFields(biomes, config);

        // remove un-used borders
        SimplifyBoard(biomes, config);

        // set correct values to _topLeft abd _bottomRight
        BlendWithNeighbors(biomes, _topLeft);
        BlendWithNeighbors(biomes, _bottomRight);

        // create borders
        SurroundWithBorderTiles(biomes, config.Border, config.BorderBiome);

        return biomes;
    }

    private static (IDictionary<TilePosition, Biome>, TilePosition, TilePosition) CreateBoardWithBaseBiome(LandScaperConfig config) {
        var biomes = new Dictionary<TilePosition, Biome>();
        var half = config.WidthInTiles / 2;
        var topLeft = new TilePosition(-half, 0);
        var bottomRight = new TilePosition(config.WidthInTiles - half - 1, config.HeightInTiles - 1);

        biomes.Add(topLeft, Biome.Air);
        if (topLeft != bottomRight) {
            biomes.Add(bottomRight, Biome.Air);
        }

        return (biomes, topLeft, bottomRight);
    }

    private void CreateGaußianLines(IDictionary<TilePosition, Biome> biomes, TilePosition addition, Biome boarderBiome) {
        var (currentX, currentY) = (_topLeft.X + addition.X, _topLeft.Y + addition.Y);
        while (currentX < _bottomRight.X && currentY < _bottomRight.Y) {
            // this iterates either over x or y
            CreateGaußianLine(
                biomes,
                new TilePosition(currentX, currentY),
                (CreateIncrementOrGaußianLineFunction(addition.X == 0), CreateIncrementOrGaußianLineFunction(addition.Y == 0)),
                _bottomRight,
                boarderBiome);

            currentX += addition.X;
            currentY += addition.Y;
        }
    }

    private void CreateGaußianLine(IDictionary<TilePosition, Biome> biomes, TilePosition start,
        (Func<int, int> X, Func<int, int> Y) increment,
        TilePosition end, Biome boarderBiome) {
        var (currentX, currentY) = (start.X, start.Y);
        biomes[new TilePosition(currentX, currentY)] = boarderBiome;

        while (currentX <= end.X && currentY <= end.Y) {
            var nextX = increment.X(currentX);
            var nextY = increment.Y(currentY);

            foreach (var x in CalculateActualCoordinates(currentX, nextX)) {
                foreach (var y in CalculateActualCoordinates(currentY, nextY)) {
                    if (IsInBorder(new TilePosition(x, y))) {
                        biomes[new TilePosition(x, y)] = boarderBiome;
                    }
                }
            }

            currentX = nextX;
            currentY = nextY;
        }
    }

    internal static IEnumerable<int> CalculateActualCoordinates(int current, int next) {
        if (current == next) {
            // there is no change in coordinates
            yield return current;
            yield break;
        }

        if (current < next) {
            for (var c = current + 1; c <= next; c++) {
                yield return c;
            }

            yield break;
        }

        // current > next
        for (var c = next; c <= current - 1; c++) {
            yield return c;
        }
    }

    private Func<int, int> CreateIncrementOrGaußianLineFunction(bool simpleIncrement) {
        // it's a simple increment function
        if (simpleIncrement) {
            return coord => coord + 1;
        }

        // if not, it should be a Gaußian line
        return coord => GaußianLineFunction(coord);
    }

    private int GaußianLineFunction(int coord, double standardDeviation = 1) {
        return coord + (int) _random.NextGaußian(standardDeviation: standardDeviation);
    }

    private bool IsInBorder(TilePosition point) {
        return _topLeft.X <= point.X && point.X <= _bottomRight.X && _topLeft.Y <= point.Y && point.Y <= _bottomRight.Y;
    }

    private void RemovePointsOutOfBorder(IDictionary<TilePosition, Biome> biomes) {
        var pointsToRemove = biomes.Keys
            .Where(p => (p.X < _topLeft.X || p.X > _bottomRight.X) && (p.Y < _topLeft.Y || p.Y > _bottomRight.Y))
            .ToArray();

        foreach (var point in pointsToRemove) {
            biomes.Remove(point);
        }
    }

    private void FillAiryFields(IDictionary<TilePosition, Biome> biomes, LandScaperConfig config) {
        var biomesHeight = config.HeightInTiles - config.AirOnTop;
        var sumOfQuotas = config.PartOfBoardQuotas.Values.Sum();
        var parts = config.PartOfBoardQuotas.Keys.OrderBy(p => p.Order).ToArray();
        var topYs = config.PartOfBoardQuotas.OrderBy(kv => kv.Key.Order).Select(kv =>
            kv.Key.Equals(PartOfBoard.AirOnTop)
                ? config.AirOnTop
                : kv.Value / sumOfQuotas * biomesHeight).ToArray();

        for (var x = _topLeft.X; x <= _bottomRight.X; x++) {
            for (var y = _topLeft.Y; y <= _bottomRight.Y; y++) {
                if (!biomes.ContainsKey(new TilePosition(x, y))) {
                    var allAiryFieldsAround = FindAiryFieldsAroundStart(biomes, new TilePosition(x, y));
                    var middleY = (float) Math.Round(allAiryFieldsAround.Select(p => p.Y).Average());

                    if (allAiryFieldsAround.Any(p => p.Y == 0) && config.AirOnTop > 0) {
                        // this space ist at the top, so it will be airy
                        FillFieldsWithBiome(biomes, allAiryFieldsAround, Biome.Air);
                        continue;
                    }

                    var wasFilled = false;
                    for (var p = 0; p < parts.Length; p++) {
                        var maxY = topYs[p];
                        if (middleY <= maxY) {
                            if (!parts[p].Equals(PartOfBoard.AirOnTop) || config.AirOnTop > 0) {
                                // we only allow filling of air on top if it's activated
                                FillFieldsWithPart(biomes, allAiryFieldsAround, parts[p], config);
                                wasFilled = true;
                                break;
                            }
                        }

                        middleY -= maxY;
                    }

                    if (!wasFilled) {
                        throw new Exception($"({x}|{y}) could not be filled (middle Y = {middleY}, current max Y = {string.Join(", ", topYs)}).");
                    }
                }
            }
        }
    }

    private void FillFieldsWithPart(IDictionary<TilePosition, Biome> biomes, ICollection<TilePosition> points, PartOfBoard part,
        LandScaperConfig config) {
        // figure out which biome to use
        var quotas = part.Biomes.Select(b => config.BiomeQuotas[b]).ToArray();
        var sumOfQuotas = quotas.Sum();
        var random = _random.NextDouble() * sumOfQuotas;

        var i = 0;
        while (i < quotas.Length) {
            if (random < quotas[i]) {
                FillFieldsWithBiome(biomes, points, part.Biomes[i]);
                break;
            }

            // make the random value smaller  and try again
            random -= quotas[i];
            i++;
        }
    }

    private static void FillFieldsWithBiome(IDictionary<TilePosition, Biome> biomes, IEnumerable<TilePosition> points, Biome biome) {
        foreach (var point in points) {
            biomes[point] = biome;
        }
    }

    private IList<TilePosition> FindAiryFieldsAroundStart(IDictionary<TilePosition, Biome> biomes, TilePosition start) {
        var result = new List<TilePosition>();
        FindAiryFieldsAround(biomes, result, start);
        return result;
    }

    private void FindAiryFieldsAround(IDictionary<TilePosition, Biome> biomes, IList<TilePosition> result, TilePosition start) {
        result.Add(start);

        foreach (var neighbor in FindNeighbors(start)) {
            if (biomes.ContainsKey(neighbor)) {
                // there already is an entry, so we don't need to check further
                continue;
            }

            if (result.Contains(neighbor)) {
                // we already checked this field
                continue;
            }

            // so be should add this field to the result and check from there
            FindAiryFieldsAround(biomes, result, neighbor);
        }
    }

    private IEnumerable<TilePosition> FindNeighbors(TilePosition start) {
        for (var xPlus = -1; xPlus <= 1; xPlus++) {
            for (var yPlus = -1; yPlus <= 1; yPlus++) {
                if ((xPlus == 0) == (yPlus == 0)) {
                    // if both are not 0 (e.g. -1|1) or both are 0 (0|0) we don't need to check.
                    continue;
                }

                var neighbor = new TilePosition(X: start.X + xPlus, Y: start.Y + yPlus);
                if (!IsInBorder(neighbor)) {
                    continue;
                }

                yield return neighbor;
            }
        }
    }

    private void BlendWithNeighbors(IDictionary<TilePosition, Biome> biomes, TilePosition point) {
        var anyNeighbor = FindNeighbors(point).FirstOrDefault();
        if (anyNeighbor != default) {
            biomes[point] = biomes[anyNeighbor];
        }
    }

    private void SimplifyBoard(IDictionary<TilePosition, Biome> biomes, LandScaperConfig config) {
        if (!config.SimplifyAfter) return;

        // call this method as long as we find replacements
        while (RemoveUnusedBorders(biomes, config)) {
        }
    }

    private bool RemoveUnusedBorders(IDictionary<TilePosition, Biome> biomes, LandScaperConfig config) {
        var replacements = biomes
            // only check border biomes
            .Where(kv => kv.Value.Equals(config.BorderBiome))
            // find the replacement biome for every point
            .Select(kv => {
                var replacementBiome = OpposingNeighborBiomes(biomes, kv.Key, 1, 0) ?? OpposingNeighborBiomes(biomes, kv.Key, 0, 1);
                return new KeyValuePair<TilePosition, Biome?>(kv.Key, replacementBiome);
            })
            // remove what we don't need to replace
            .Where(kv => kv.Value != null)
            .ToArray();

        if (replacements.Length == 0) return false;

        foreach (var keyValuePair in replacements) {
            biomes[keyValuePair.Key] = keyValuePair.Value!.Value;
        }

        return true;
    }

    // returns the biome if both neighbor have the same biome, else null
    private Biome? OpposingNeighborBiomes(IDictionary<TilePosition, Biome> biomes, TilePosition start, int xPlus, int yPlus) {
        var before = new TilePosition(start.X - xPlus, start.Y - yPlus);
        var after = new TilePosition(start.X + xPlus, start.Y + yPlus);
        if (!IsInBorder(before) || !IsInBorder(after)) return null;
        var afterBiome = biomes[after];
        return biomes[before] == afterBiome && !afterBiome.Equals(biomes[start]) ? afterBiome : null;
    }

    private void SurroundWithBorderTiles(IDictionary<TilePosition, Biome> biomes, int border, Biome borderBiome) {
        if (border == 0) return;
        // left
        biomes.FillRectangle((_topLeft.X - border, _topLeft.Y - border), (_topLeft.X - 1, _bottomRight.Y + border), borderBiome);
        // right
        biomes.FillRectangle((_bottomRight.X + 1, _topLeft.Y - border), (_bottomRight.X + border, _bottomRight.Y + border), borderBiome);
        // top
        biomes.FillRectangle((_topLeft.X, _topLeft.Y - border), (_bottomRight.X, _topLeft.Y - 1), borderBiome);
        // bottom
        biomes.FillRectangle((_topLeft.X, _bottomRight.Y + 1), (_bottomRight.X, _bottomRight.Y + border), borderBiome);
    }
    
    private Dictionary<TilePosition, TileKind> CreateSpecialTileKinds(LandScaperConfig config, IDictionary<TilePosition, Biome> biomes)
    {
        var result = new Dictionary<TilePosition, TileKind>();
        foreach (var (tileKind, quota) in config.TileKindQuotas)
        {
            foreach (var tilePosition in CreateSpecialTileKind(biomes, tileKind, quota, config, result.Keys))
            {
                result.Add(tilePosition, tileKind);
            }
        }

        return result;
    }
    
    private IEnumerable<TilePosition> CreateSpecialTileKind(IDictionary<TilePosition, Biome> biomes, TileKind kind, float quota, LandScaperConfig config, ICollection<TilePosition> alreadyUsed)
    {
        var count = (int) Math.Round(config.HeightInTiles * config.WidthInTiles * quota);
        while (count > 0)
        {
            var x = _random.Next(config.WidthInTiles) - config.WidthInTiles / 2;
            var y = _random.Next(config.HeightInTiles);
            var position = new TilePosition(x, y);
            var biome = biomes[position];
            if (biome.AllowedTileKinds.Contains(kind) && !alreadyUsed.Contains(position))
            {
                count--;
                yield return position;
            } 
        }
    }
}