namespace LP.GameModes.Tumble;

/// <summary>
/// This game is physics-engine based and would let people tumble
/// through the cliff level.
/// </summary>
public class TumbleGame(IGameContext gameContext, Board board) : AbstractGame<Board>(gameContext, board, CreateGameSettings()) {

    public TumbleGame(IGameContext gameContext) : this(gameContext, new Board())
    {
    }

    private static GameSettings CreateGameSettings() => new()
    {
        ResourcesAreGameObjects = true,
    };
    
    protected override IPosition ToLocalPosition(IPosition position) => position.ToWorldPosition();
}