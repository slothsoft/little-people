namespace LP.GameModes;

/// <summary>
/// A basic game implementation that doesn't make assumptions about the
/// board or which mode to play.
/// </summary>
/// <typeparam name="TBoard"></typeparam>
public class AbstractGame<TBoard> : IGame<TBoard>, IUpdateContext where TBoard : IBoard, new() {

    public TBoard Board { get; }
    public IPlayer Player { get; } = new Player();
    public IEnumerable<IConstruction> GameObjects => Board.FindAllConstructions();

    public AbstractGame() : this(new TBoard())
    {
    }

    public AbstractGame(TBoard board)
    {
        Board = board;
    }

    public async Task UpdateAsync(float timePassedInSecs) {
        await GameObjects.ToArray().UpdateAsync(this, (long) (timePassedInSecs * 1000));
    }
}