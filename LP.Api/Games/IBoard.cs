namespace LP;

public interface IBoard : IHasStringify {
    IEnumerable<TilePosition> FindPresentBiomeData();
    Biome GetBiome(TilePosition tile);
    
    IEnumerable<TilePosition> FindPresentTileKindData();
    TileKind GetTileKind(TilePosition tile);
    
    void AddConstruction(IPosition position, IConstruction construction);
    void RemoveConstruction(string constructionId);

    IEnumerable<ConstructionPlacement> FindAllConstructionPlacements();

    event Action<BoardChangeEvent>? OnChange;

    int CalculateMinX();
    int CalculateMinY();
    int CalculateMaxX();
    int CalculateMaxY();
}