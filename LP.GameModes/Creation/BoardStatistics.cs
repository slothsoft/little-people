namespace LP.GameModes.Creation;

public class BoardStatistics<TConstructionInfo> {
    private readonly IBoard _board;
    private readonly IDictionary<string, object> _statistics = new Dictionary<string, object>();

    public BoardStatistics(AbstractBoard<TConstructionInfo> board) {
        _board = board;
    }

    public int MinX => GetOrCalc<int>(nameof(MinX), () => _board.FindPresentBiomeData().Select(b => b.X).Min());
    public int MaxX => GetOrCalc<int>(nameof(MaxX), () => _board.FindPresentBiomeData().Select(b => b.X).Max());
    public int Width => GetOrCalc<int>(nameof(Width), () => MaxX - MinX + 1);

    public int MinY => GetOrCalc<int>(nameof(MinY), () => _board.FindPresentBiomeData().Select(b => b.Y).Min());
    public int MaxY => GetOrCalc<int>(nameof(MaxY), () => _board.FindPresentBiomeData().Select(b => b.Y).Max());
    public int Height => GetOrCalc<int>(nameof(Height), () => MaxY - MinY + 1);

    private TResult GetOrCalc<TResult>(string id, Func<object> calculation) {
        _statistics.TryGetValue(id, out var result);
        if (result == null) {
            result = calculation();
            _statistics[id] = result;
        }

        return (TResult) result;
    }
}