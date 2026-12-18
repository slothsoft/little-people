namespace LP.GameModes.Classic;

/// <summary>
///  This game is the one I originally wanted, with the buildings
///  connected by chutes and ladders. This only needs the regular API.
/// </summary>
public class ClassicGame(IGameContext gameContext, ClassicBoard board) : AbstractGame<ClassicBoard>(gameContext, board, CreateGameSettings()) {

    public ClassicGame(IGameContext gameContext) : this(gameContext, new ClassicBoard())
    {
    }

    private static GameSettings CreateGameSettings() => new()
    {
        AllowPeopsMerge = true,
        ResourcesAreGameObjects = false,
    };

    protected override IPosition ToLocalPosition(IPosition position) => position.ToTilePosition();
}

public class ClassicBoard : AbstractBoard;