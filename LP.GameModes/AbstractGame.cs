namespace LP.GameModes;

/// <summary>
/// A basic game implementation that doesn't make assumptions about the
/// board or which mode to play.
/// </summary>
/// <typeparam name="TBoard"></typeparam>
public class AbstractGame<TBoard> : IGame<TBoard> where TBoard : IBoard, new() {

    public TBoard Board { get; } = new();

    public async Task UpdateAsync(float timePassedInSecs) {
        await Board.FindAllConstructions().UpdateAsync((long) (timePassedInSecs * 1000));
    }
}