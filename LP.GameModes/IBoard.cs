namespace LP.GameModes;

public interface IBoard : IHasStringify {
    IEnumerable<(int X, int Y)> FindPresentBiomeData();
    Biome GetBiome(int tileX, int tileY);
    IEnumerable<(int X, int Y)> FindPresentTileKindData();
    TileKind GetTileKind(int tileX, int tileY);
    void AddConstruction(int x, int y, IConstruction construction);
    IConstruction? GetConstruction(int x, int y);
    IEnumerable<IConstruction> FindAllConstructions();
    void RemoveConstruction(string constructionId);
}