namespace LP.GameModes.Classic;

/// <summary>
///  This game is the one I originally wanted, with the buildings
///  connected by chutes and ladders. This only needs the regular API.
/// </summary>
public class ClassicGame(IGameContext gameContext, ClassicBoard board, IGameSettings? gameSettings = null) : AbstractGame<ClassicBoard>(gameContext, board, gameSettings ?? CreateGameSettings()) {

    public ClassicGame(IGameContext gameContext, IGameSettings? gameSettings = null) : this(gameContext, new ClassicBoard(), gameSettings)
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