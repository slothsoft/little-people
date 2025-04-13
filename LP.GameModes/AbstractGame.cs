namespace LP.GameModes;

/// <summary>
/// A basic game implementation that doesn't make assumptions about the
/// board or which mode to play.
/// </summary>
/// <typeparam name="TBoard"></typeparam>
public class AbstractGame<TBoard> : IGame<TBoard>, IUpdateContext where TBoard : IBoard, new() {

    public TBoard Board { get; } = new();
    public IPlayer Player { get; } = new Player();
    public IEnumerable<IConstruction> GameObjects => Board.FindAllConstructions();

    public async Task UpdateAsync(float timePassedInSecs) {
        await GameObjects.ToArray().UpdateAsync(this, (long) (timePassedInSecs * 1000));
    }
}