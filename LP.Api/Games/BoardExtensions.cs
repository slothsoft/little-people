namespace LP;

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

        public IConstruction? GetConstruction(IPosition position)
        {
            return board.GetConstructionPlacement(position)?.Construction;
        }
        
        public ConstructionPlacement? GetConstructionPlacement(IPosition position)
        {
            var worldPosition = position.ToWorldPosition();
            return board.FindAllConstructionPlacements().Where(c =>
            {
                var cPos = c.Position.ToWorldPosition();
                var maxX = cPos.X + c.Size.X;
                var maxY = cPos.Y + c.Size.Y;
                return cPos.X <= worldPosition.X && worldPosition.X <= maxX && cPos.Y <= worldPosition.Y && worldPosition.Y <= maxY;
            }).FirstOrDefault();
        }

        public IEnumerable<IConstruction> FindAllConstructions()
        {
            return board.FindAllConstructionPlacements().Select(p => p.Construction);
        }

        public IEnumerable<ConstructionPlacement> FindConstructionPlacements(IPosition position, IPosition size)
        {
            foreach (var tilePosition in position.GenerateTilePositions(size))
            {
                var constructionInfo = board.GetConstructionPlacement(tilePosition);
                if (constructionInfo is not null)
                {
                    yield return constructionInfo;
                }
            }
        }
    }
    
    public static void AddConstruction(this IBoard board, IPosition position, ConstructionDescriptor descriptor) {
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