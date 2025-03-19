namespace LP.GameModes;

public static class BoardUtils {
    public static void AddConstruction(this IBoard board, int x, int y, ConstructionDescriptor descriptor) {
        board.AddConstruction(x, y, descriptor.Factory());
    }

    public static void RemoveConstruction(this IBoard board, IConstruction construction) {
        board.RemoveConstruction(construction.Id);
    }
}