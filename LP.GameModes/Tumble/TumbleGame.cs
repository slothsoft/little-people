namespace LP.GameModes.Tumble;

/// <summary>
/// This game is physics-engine based and would let people tumble
/// through the cliff level.
/// </summary>
public class TumbleGame(IGameContext gameContext, TumbleBoard board, IGameSettings? gameSettings = null) : AbstractGame<TumbleBoard>(gameContext, board, gameSettings ?? CreateGameSettings()) {

    public TumbleGame(IGameContext gameContext, IGameSettings? gameSettings = null) : this(gameContext, new TumbleBoard(), gameSettings)
    {
    }

    private static GameSettings CreateGameSettings() => new()
    {
        AllowPeopsMerge = false,
        ResourcesAreGameObjects = true,
    };
    
    protected override IPosition ToLocalPosition(IPosition position) => position.ToWorldPosition();
}

public class TumbleBoard : AbstractBoard;