namespace LP.GameModes;

public interface IBoard {
    Biom GetBiom(int tileX, int tileY);
    TileKind GetTileKind(int tileX, int tileY);
    void AddConstruction(int x, int y, IConstruction construction);
    IConstruction? GetConstruction(int x, int y);
    IEnumerable<IConstruction> FindAllConstructions();
    void RemoveConstruction(string constructionId);
}