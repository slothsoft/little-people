namespace LP.GameModes;

public static class BoardExtensions {

    extension(IBoard board)
    {
        public void RemoveConstruction(IConstruction construction) {
            board.RemoveConstruction(construction.Id);
        }

        public Biome GetBiome(int x, int y)
        {
            return board.GetBiome(new TilePosition(x, y));
        }

        public TileKind GetTileKind(int x, int y)
        {
            return board.GetTileKind(new TilePosition(x, y));
        }
        
        public TilePosition CalculateMinPosition()
        {
            return new TilePosition(board.CalculateMinX(), board.CalculateMinY());
        }
        
        public TilePosition CalculateMaxPosition()
        {
            return new TilePosition(board.CalculateMaxX(), board.CalculateMaxY());
        }
    }
    
    public static void AddConstruction<TPosition>(this IBoard<TPosition> board, TPosition position, ConstructionDescriptor descriptor) {
        board.AddConstruction(position, descriptor.Factory());
    }

    public static void FillRectangle<TValue>(this IDictionary<TilePosition, TValue> values, (int X, int Y) from, (int X, int Y) to, TValue setValue) {
        var (minX, maxX) = (Math.Min(from.X, to.X), Math.Max(from.X, to.X));
        var (minY, maxY) = (Math.Min(from.Y, to.Y), Math.Max(from.Y, to.Y));

        for (var x = minX; x <= maxX; x++) {
            for (var y = minY; y <= maxY; y++) {
                values[new TilePosition(x, y)] = setValue;
            }
        }
    }

}