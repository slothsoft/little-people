namespace LP.GameModes;

public interface IBoard : IHasStringify {
    IEnumerable<TilePosition> FindPresentBiomeData();
    Biome GetBiome(TilePosition tile);
    
    IEnumerable<TilePosition> FindPresentTileKindData();
    TileKind GetTileKind(TilePosition tile);
    
    void AddConstruction(IPosition position, IConstruction construction);
    void RemoveConstruction(string constructionId);
    IConstruction? GetConstruction(IPosition position);
    IEnumerable<IConstruction> FindAllConstructions();
    IEnumerable<ConstructionInfo> FindConstructionInfos(IPosition position, IPosition size);
    event Action<BoardChangeEvent>? Changed;

    int CalculateMinX();
    int CalculateMinY();
    int CalculateMaxX();
    int CalculateMaxY();
}