namespace LP.GameModes;

public static class BoardUtils {
    public static void AddConstruction(this IBoard board, int x, int y, ConstructionDescriptor descriptor) {
        board.AddConstruction(x, y, descriptor.Factory());
    }

    public static void RemoveConstruction(this IBoard board, IConstruction construction) {
        board.RemoveConstruction(construction.Id);
    }

    public static void FillRectangle<TValue>(this IDictionary<(int X, int Y), TValue> values, (int X, int Y) from, (int X, int Y) to, TValue setValue) {
        var (minX, maxX) = (Math.Min(from.X, to.X), Math.Max(from.X, to.X));
        var (minY, maxY) = (Math.Min(from.Y, to.Y), Math.Max(from.Y, to.Y));

        for (var x = minX; x <= maxX; x++) {
            for (var y = minY; y <= maxY; y++) {
                values[(x, y)] = setValue;
            }
        }
    }

}