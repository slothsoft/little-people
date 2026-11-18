namespace LP.GameModes.Classic;

/// <summary>
///  This game is the one I originally wanted, with the buildings
///  connected by chutes and ladders. This only needs the regular API.
/// </summary>
public class ClassicGame(IGameContext gameContext, ClassicBoard board) : AbstractGame<ClassicBoard>(gameContext, board) {

    public ClassicGame(IGameContext gameContext) : this(gameContext, new ClassicBoard())
    {
    }
}

public class ClassicBoard : AbstractBoard<TilePosition> {
    protected override ConstructionInfo<TilePosition>? GetConstructionInfo(TilePosition position)
    {
        return Constructions.Where(c =>
        {
            var minX = c.Position.X;
            var minY = c.Position.Y;
            var maxX = c.Position.X + c.Size.X;
            var maxY = c.Position.Y + c.Size.Y;

            return minX <= position.X && position.X <= maxX && minY <= position.Y && position.Y <= maxY;
        }).FirstOrDefault();
    }
}