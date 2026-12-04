using System.Text;
using LP.GameModes.Creation;

namespace LP.GameModes;

/// <summary>
/// This is a basic board that makes no assumptions about where and how constructions are placed. 
/// </summary>
public abstract class AbstractBoard : IBoard {
    
    public IDictionary<TilePosition, Biome> Biomes { get; init; } = new Dictionary<TilePosition, Biome>();
    public IDictionary<TilePosition, TileKind> TileKinds { get; init;  } = new Dictionary<TilePosition, TileKind>();
    protected readonly List<ConstructionInfo> Constructions = new();
    public event Action<BoardChangeEvent>? OnChange;

    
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
    
    
    public void AddConstruction(IPosition position, IConstruction construction) {
        Constructions.Add(new ConstructionInfo(construction, position, new TilePosition(1, 1)));
        OnChange?.Invoke(new BoardChangeEvent(BoardChangeType.ConstructionAdded, this, position));
    }

    public IConstruction? GetConstruction(IPosition position)
    {
        return GetConstructionInfo(position)?.Construction;
    }
    
    protected abstract ConstructionInfo? GetConstructionInfo(IPosition position);

    public IEnumerable<IConstruction> FindAllConstructions() {
        return Constructions.Select(i => i.Construction);
    }

    public void RemoveConstruction(string constructionId)
    {
        var foundConstruction = Constructions.SingleOrDefault(i => i.Construction.Id == constructionId);
        if (foundConstruction is null) return;
        Constructions.Remove(foundConstruction);
        OnChange?.Invoke(new BoardChangeEvent(BoardChangeType.ConstructionRemoved, this, foundConstruction.Position));
    }

    public IEnumerable<ConstructionInfo> FindAllConstructionInfos()
    {
        return Constructions.AsReadOnly();
    }

    public IEnumerable<ConstructionInfo> FindConstructionInfos(IPosition position, IPosition size)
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