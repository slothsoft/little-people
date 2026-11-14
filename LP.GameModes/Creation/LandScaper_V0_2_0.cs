using LP.Utils;

namespace LP.GameModes.Creation;

/// <summary>
/// Created in Milestone 0.2.0
/// </summary>
public class LandScaper_V0_2_0<TBoard, TConstructionInfo> : ILandScaper<TBoard>
    where TBoard : AbstractBoard<TConstructionInfo>, new() {

    private static readonly Random DefaultRandom = new();

    private Random _random = DefaultRandom;

    private (int X, int Y) _topLeft = (-1, -1);
    private (int X, int Y) _bottomRight = (-1, -1);

    public TBoard Create(LandScaperConfig config) {
        _random = new Random(config.Seed.GetHashCode());
        var biomes = CreateBiomes(config);

        return new TBoard {
            Biomes = biomes,
        };
    }

    private IDictionary<(int X, int Y), Biome> CreateBiomes(LandScaperConfig config) {
        // create an "airy" (haha) board to work on
        (var biomes, _topLeft, _bottomRight) = CreateBoardWithBaseBiome(config);

        // create horizontal and vertical Gaußian lines to create a kinda wonky chess board pattern that will get painted in later
        CreateGaußianLines(biomes, (0, config.BiomeHeight), config.BorderBiome); // horizontal 
        CreateGaußianLines(biomes, (config.BiomeWidth, 0), config.BorderBiome); // vertical

        // this Gaußian line is the upper border
        if (config.AirOnTop > 0 && config.AirOnTop < config.HeightInTiles) {
            CreateGaußianLine(
                biomes,
                (0, config.AirOnTop),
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

    private static (IDictionary<(int X, int Y), Biome>, (int X, int Y), (int X, int Y)) CreateBoardWithBaseBiome(LandScaperConfig config) {
        var biomes = new Dictionary<(int X, int Y), Biome>();
        var half = config.WidthInTiles / 2;
        var topLeft = (-half, 0);
        var bottomRight = (config.WidthInTiles - half - 1, config.HeightInTiles - 1);

        biomes.Add(topLeft, Biome.Air);
        if (topLeft != bottomRight) {
            biomes.Add(bottomRight, Biome.Air);
        }

        return (biomes, topLeft, bottomRight);
    }

    private void CreateGaußianLines(IDictionary<(int X, int Y), Biome> biomes, (int X, int Y) addition, Biome boarderBiome) {
        var (currentX, currentY) = (_topLeft.X + addition.X, _topLeft.Y + addition.Y);
        while (currentX < _bottomRight.X && currentY < _bottomRight.Y) {
            // this iterates either over x or y
            CreateGaußianLine(
                biomes,
                (currentX, currentY),
                (CreateIncrementOrGaußianLineFunction(addition.X == 0), CreateIncrementOrGaußianLineFunction(addition.Y == 0)),
                _bottomRight,
                boarderBiome);

            currentX += addition.X;
            currentY += addition.Y;
        }
    }

    private void CreateGaußianLine(IDictionary<(int X, int Y), Biome> biomes, (int X, int Y) start,
        (Func<int, int> X, Func<int, int> Y) increment,
        (int X, int Y) end, Biome boarderBiome) {
        var (currentX, currentY) = (start.X, start.Y);
        biomes[(currentX, currentY)] = boarderBiome;

        while (currentX <= end.X && currentY <= end.Y) {
            var nextX = increment.X(currentX);
            var nextY = increment.Y(currentY);

            foreach (var x in CalculateActualCoordinates(currentX, nextX)) {
                foreach (var y in CalculateActualCoordinates(currentY, nextY)) {
                    if (IsInBorder((x, y))) {
                        biomes[(x, y)] = boarderBiome;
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

    private bool IsInBorder((int X, int Y) point) {
        return _topLeft.X <= point.X && point.X <= _bottomRight.X && _topLeft.Y <= point.Y && point.Y <= _bottomRight.Y;
    }

    private void RemovePointsOutOfBorder(IDictionary<(int X, int Y), Biome> biomes) {
        var pointsToRemove = biomes.Keys
            .Where(p => (p.X < _topLeft.X || p.X > _bottomRight.X) && (p.Y < _topLeft.Y || p.Y > _bottomRight.Y))
            .ToArray();

        foreach (var point in pointsToRemove) {
            biomes.Remove(point);
        }
    }

    private void FillAiryFields(IDictionary<(int X, int Y), Biome> biomes, LandScaperConfig config) {
        var biomesHeight = config.HeightInTiles - config.AirOnTop;
        var sumOfQuotas = config.PartOfBoardQuotas.Values.Sum();
        var parts = config.PartOfBoardQuotas.Keys.OrderBy(p => p.Order).ToArray();
        var topYs = config.PartOfBoardQuotas.OrderBy(kv => kv.Key.Order).Select(kv =>
            kv.Key.Equals(PartOfBoard.AirOnTop)
                ? config.AirOnTop
                : kv.Value / sumOfQuotas * biomesHeight).ToArray();

        for (var x = _topLeft.X; x <= _bottomRight.X; x++) {
            for (var y = _topLeft.Y; y <= _bottomRight.Y; y++) {
                if (!biomes.ContainsKey((x, y))) {
                    var allAiryFieldsAround = FindAiryFieldsAroundStart(biomes, (x, y));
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

    private void FillFieldsWithPart(IDictionary<(int X, int Y), Biome> biomes, ICollection<(int X, int Y)> points, PartOfBoard part,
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

    private static void FillFieldsWithBiome(IDictionary<(int X, int Y), Biome> biomes, IEnumerable<(int X, int Y)> points, Biome biome) {
        foreach (var point in points) {
            biomes[point] = biome;
        }
    }

    private IList<(int X, int Y)> FindAiryFieldsAroundStart(IDictionary<(int X, int Y), Biome> biomes, (int X, int Y) start) {
        var result = new List<(int X, int Y)>();
        FindAiryFieldsAround(biomes, result, start);
        return result;
    }

    private void FindAiryFieldsAround(IDictionary<(int X, int Y), Biome> biomes, IList<(int X, int Y)> result, (int X, int Y) start) {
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

    private IEnumerable<(int X, int Y)> FindNeighbors((int X, int Y) start) {
        for (var xPlus = -1; xPlus <= 1; xPlus++) {
            for (var yPlus = -1; yPlus <= 1; yPlus++) {
                if ((xPlus == 0) == (yPlus == 0)) {
                    // if both are not 0 (e.g. -1|1) or both are 0 (0|0) we don't need to check.
                    continue;
                }

                var neighbor = (X: start.X + xPlus, Y: start.Y + yPlus);
                if (!IsInBorder(neighbor)) {
                    continue;
                }

                yield return neighbor;
            }
        }
    }

    private void BlendWithNeighbors(IDictionary<(int X, int Y), Biome> biomes, (int X, int Y) point) {
        var anyNeighbor = FindNeighbors(point).FirstOrDefault();
        if (anyNeighbor != default) {
            biomes[point] = biomes[anyNeighbor];
        }
    }

    private void SimplifyBoard(IDictionary<(int X, int Y), Biome> biomes, LandScaperConfig config) {
        if (!config.SimplifyAfter) return;

        // call this method as long as we find replacements
        while (RemoveUnusedBorders(biomes, config)) {
        }
    }

    private bool RemoveUnusedBorders(IDictionary<(int X, int Y), Biome> biomes, LandScaperConfig config) {
        var replacements = biomes
            // only check border biomes
            .Where(kv => kv.Value.Equals(config.BorderBiome))
            // find the replacement biome for every point
            .Select(kv => {
                var replacementBiome = OpposingNeighborBiomes(biomes, kv.Key, 1, 0) ?? OpposingNeighborBiomes(biomes, kv.Key, 0, 1);
                return new KeyValuePair<(int X, int Y), Biome?>(kv.Key, replacementBiome);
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
    private Biome? OpposingNeighborBiomes(IDictionary<(int X, int Y), Biome> biomes, (int X, int Y) start, int xPlus, int yPlus) {
        var before = (start.X - xPlus, start.Y - yPlus);
        var after = (start.X + xPlus, start.Y + yPlus);
        if (!IsInBorder(before) || !IsInBorder(after)) return null;
        var afterBiome = biomes[after];
        return biomes[before] == afterBiome && !afterBiome.Equals(biomes[start]) ? afterBiome : null;
    }

    private void SurroundWithBorderTiles(IDictionary<(int X, int Y), Biome> biomes, int border, Biome borderBiome) {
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
}