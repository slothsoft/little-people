namespace LP.GameModes.Tumble;

/// <summary>
/// This game is physics-engine based and would let people tumble
/// through the cliff level.
/// </summary>
public class TumbleGame(IGameContext gameContext, TumbleBoard board) : AbstractGame<TumbleBoard>(gameContext, board) {

    public TumbleGame(IGameContext gameContext) : this(gameContext, new TumbleBoard())
    {
    }
}

public class TumbleBoard : AbstractBoard<WorldPosition> {

    protected override ConstructionInfo<WorldPosition>? GetConstructionInfo(WorldPosition position)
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