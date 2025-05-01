namespace LP.GameModes;

/// <summary>
/// This is a basic board that makes no assumptions about where and how constructions are placed. 
/// </summary>
public abstract class AbstractBoard<TConstructionInfo> : IBoard {

    protected readonly IDictionary<(int X, int Y), TConstructionInfo> Constructions = new Dictionary<(int X, int Y), TConstructionInfo>();
    internal IDictionary<(int X, int Y), Biome> Biomes = new Dictionary<(int X, int Y), Biome>();
    internal IDictionary<(int X, int Y), TileKind> TileKinds = new Dictionary<(int X, int Y), TileKind>();

    public IEnumerable<(int X, int Y)> FindPresentBiomeData() {
        return Biomes.Keys;
    }

    public Biome GetBiome(int tileX, int tileY) {
        return Biomes.TryGetValue((tileX, tileY), out var biom) ? biom : Biome.Rocky;
    }

    public IEnumerable<(int X, int Y)> FindPresentTileKindData() {
        return TileKinds.Keys;
    }

    public TileKind GetTileKind(int tileX, int tileY) {
        return TileKinds.TryGetValue((tileX, tileY), out var kind) ? kind : TileKind.Nothing;
    }

    public void AddConstruction(int x, int y, IConstruction construction) {
        Constructions.Add((x, y), CreateConstructionInfo(construction));
    }

    protected abstract TConstructionInfo CreateConstructionInfo(IConstruction construction);
    public abstract IConstruction? GetConstruction(int x, int y);
    protected abstract IConstruction GetConstructionFrom(TConstructionInfo constructionInfo);

    public IEnumerable<IConstruction> FindAllConstructions() {
        return Constructions.Values.Select(GetConstructionFrom);
    }

    public void RemoveConstruction(string constructionId) {
        var construction = Constructions.SingleOrDefault(c => GetConstructionFrom(c.Value).Id == constructionId);
        Constructions.Remove(construction);
    }
}