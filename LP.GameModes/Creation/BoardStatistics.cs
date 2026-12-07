namespace LP.GameModes.Creation;

public class BoardStatistics {
    private readonly IBoard _board;
    private readonly IDictionary<string, object> _statistics = new Dictionary<string, object>();

    public BoardStatistics(IBoard board) {
        _board = board;
    }

    public int MinX => GetOrCalc(nameof(MinX), () => _board.CalculateMinX());
    public int MaxX => GetOrCalc(nameof(MaxX), () => _board.CalculateMaxX());
    public int Width => GetOrCalc(nameof(Width), () => MaxX - MinX + 1);

    public int MinY => GetOrCalc(nameof(MinY), () => _board.CalculateMinY());
    public int MaxY => GetOrCalc(nameof(MaxY), () => _board.CalculateMaxY());
    public int Height => GetOrCalc(nameof(Height), () => MaxY - MinY + 1);

    private TResult GetOrCalc<TResult>(string id, Func<TResult> calculation) {
        _statistics.TryGetValue(id, out var result);
        if (result == null) {
            result = calculation()!;
            _statistics[id] = result;
        }

        return (TResult) result;
    }
}