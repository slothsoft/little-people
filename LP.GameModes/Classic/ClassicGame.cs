namespace LP.GameModes.Classic;

/// <summary>
///  This game is the one I originally wanted, with the buildings
///  connected by chutes and ladders. This only needs the regular API.
/// </summary>
public class ClassicGame(IGameContext gameContext, Board board) : AbstractGame<Board>(gameContext, board, CreateGameSettings()) {

    public ClassicGame(IGameContext gameContext) : this(gameContext, new Board())
    {
    }

    private static GameSettings CreateGameSettings() => new()
    {
        ResourcesAreGameObjects = false,
    };

    protected override IPosition ToLocalPosition(IPosition position) => position.ToTilePosition();
}