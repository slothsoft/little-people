namespace LP.GameModes;

/// <summary>
/// A basic game implementation that doesn't make assumptions about the
/// board or which mode to play.
/// </summary>
/// <typeparam name="TBoard"></typeparam>
public class AbstractGame<TBoard> : IGame<TBoard>, IUpdateContext where TBoard : IBoard, new() {

    public TBoard Board { get; }
    public IBoard BaseBoard => Board;
    public IPlayer Player { get; } = new Player();
    public IGameContext GameContext { get; }
    public IEnumerable<IConstruction> GameObjects => Board.FindAllConstructions();

    public AbstractGame(IGameContext gameContext) : this(gameContext, new TBoard())
    {
    }

    public AbstractGame(IGameContext gameContext, TBoard board)
    {
        GameContext = gameContext;
        Board = board;
    }

    public async Task UpdateAsync(float timePassedInSecs) {
        await GameObjects.ToArray().UpdateAsync(this, (long) (timePassedInSecs * 1000));
    }
}