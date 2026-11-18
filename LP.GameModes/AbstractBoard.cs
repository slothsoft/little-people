using System.Text;
using LP.GameModes.Creation;

namespace LP.GameModes;

/// <summary>
/// This is a basic board that makes no assumptions about where and how constructions are placed. 
/// </summary>
public abstract class AbstractBoard : IBoard {
    public IDictionary<TilePosition, Biome> Biomes { get; init; } = new Dictionary<TilePosition, Biome>();
    internal IDictionary<TilePosition, TileKind> TileKinds { get; } = new Dictionary<TilePosition, TileKind>();

    public IEnumerable<TilePosition> FindPresentBiomeData() {
        return Biomes.Keys;
    }

    public Biome GetBiome(TilePosition tile) {
        return Biomes.TryGetValue(tile, out var biom) ? biom : Biome.Air;
    }

    public IEnumerable<TilePosition> FindPresentTileKindData() {
        return TileKinds.Keys;
    }

    public TileKind GetTileKind(TilePosition tile) {
        return TileKinds.TryGetValue(tile, out var kind) ? kind : TileKind.Nothing;
    }

    public abstract IEnumerable<IConstruction> FindAllConstructions();

    public abstract void RemoveConstruction(string constructionId);

    public string Stringify() {
        var result = new StringBuilder();
        var statistics = new BoardStatistics(this);
        for (var y = statistics.MinY; y <= statistics.MaxY; y++) {
            for (var x = statistics.MinX; x <= statistics.MaxX; x++) {
                var biome = GetBiome(new TilePosition(x, y));
                result.Append(biome.Equals(Biome.Air) ? ' ' : biome.Ordinal.ToString());
            }

            result.Append(Environment.NewLine);
        }

        return result.ToString();
    }

    public int CalculateMinX() => Biomes.Keys.Concat(TileKinds.Keys).Min(i => i.X);
    public int CalculateMinY() => Biomes.Keys.Concat(TileKinds.Keys).Min(i => i.Y);
    public int CalculateMaxX() => Biomes.Keys.Concat(TileKinds.Keys).Max(i => i.X);
    public int CalculateMaxY() => Biomes.Keys.Concat(TileKinds.Keys).Max(i => i.Y);
}

public abstract class AbstractBoard<TPosition> : AbstractBoard, IBoard<TPosition> where TPosition : IPosition<TPosition> {

    protected readonly List<ConstructionInfo<TPosition>> Constructions = new();

    public void AddConstruction(TPosition position, IConstruction construction) {
        Constructions.Add(new ConstructionInfo<TPosition>(construction, position, new TilePosition(1, 1)));
    }

    public IConstruction? GetConstruction(TPosition position)
    {
        return GetConstructionInfo(position)?.Construction;
    }
    
    protected abstract ConstructionInfo<TPosition>? GetConstructionInfo(TPosition position);

    public override IEnumerable<IConstruction> FindAllConstructions() {
        return Constructions.Select(i => i.Construction);
    }

    public override void RemoveConstruction(string constructionId) {
        Constructions.RemoveAll(i => i.Construction.Id == constructionId);
    }

    public IEnumerable<ConstructionInfo<TPosition>> FindConstructionInfos(TPosition position, TPosition size)
    {
        foreach (var tilePosition in position.GenerateTilePositions(size))
        {
            var constructionInfo = GetConstructionInfo(tilePosition);
            if (constructionInfo is not null)
            {
                yield return constructionInfo;
            }
        }
    }
}