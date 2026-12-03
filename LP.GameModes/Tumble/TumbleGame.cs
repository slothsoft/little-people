namespace LP.GameModes.Tumble;

/// <summary>
/// This game is physics-engine based and would let people tumble
/// through the cliff level.
/// </summary>
public class TumbleGame(IGameContext gameContext, TumbleBoard board) : AbstractGame<TumbleBoard>(gameContext, board, CreateGameSettings()) {

    public TumbleGame(IGameContext gameContext) : this(gameContext, new TumbleBoard())
    {
    }

    private static GameSettings CreateGameSettings() => new()
    {
        AllowPeopsMerge = false,
        ResourcesAreGameObjects = true,
    };
    
    protected override IPosition ToLocalPosition(IPosition position) => position.ToWorldPosition();
}

public class TumbleBoard : AbstractBoard {

    protected override ConstructionInfo? GetConstructionInfo(IPosition position)
    {
        var worldPosition = position.ToWorldPosition();
        return Constructions.Where(c =>
        {
            var cPos = c.Position.ToWorldPosition();
            var maxX = cPos.X + c.Size.X;
            var maxY = cPos.Y + c.Size.Y;
            return cPos.X <= worldPosition.X && worldPosition.X <= maxX && cPos.Y <= worldPosition.Y && worldPosition.Y <= maxY;
        }).FirstOrDefault();
    }
}