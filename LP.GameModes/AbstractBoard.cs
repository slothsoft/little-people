namespace LP.GameModes;

/// <summary>
/// This is a basic board that makes no assumptions about where and how constructions are placed. 
/// </summary>
public abstract class AbstractBoard<TConstructionInfo> : IBoard {

    protected IDictionary<(int X, int Y), TConstructionInfo> Constructions = new Dictionary<(int X, int Y), TConstructionInfo>();
    protected IDictionary<(int X, int Y), Biom> Bioms = new Dictionary<(int X, int Y), Biom>();

    public Biom GetBiom(int tileX, int tileY) {
        return Bioms.TryGetValue((tileX, tileY), out var biom) ? biom : Biom.Rocky;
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