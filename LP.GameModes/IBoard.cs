namespace LP.GameModes;

public interface IBoard : IHasStringify {
    IEnumerable<TilePosition> FindPresentBiomeData();
    Biome GetBiome(TilePosition tile);
    
    IEnumerable<TilePosition> FindPresentTileKindData();
    TileKind GetTileKind(TilePosition tile);
    
    IEnumerable<IConstruction> FindAllConstructions();
    void RemoveConstruction(string constructionId);

    int CalculateMinX();
    int CalculateMinY();
    int CalculateMaxX();
    int CalculateMaxY();
}

public interface IBoard<in TPosition> : IBoard
{
    void AddConstruction(TPosition position, IConstruction construction);
    IConstruction? GetConstruction(TPosition position);
}