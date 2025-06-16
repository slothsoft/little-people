namespace LP.GameModes.Creation;

public class BoardStatistics<TConstructionInfo> {
    private readonly IBoard _board;
    private readonly IDictionary<string, object> _statistics = new Dictionary<string, object>();

    public BoardStatistics(AbstractBoard<TConstructionInfo> board) {
        _board = board;
    }

    public int MinX => GetOrCalc(nameof(MinX), () => _board.FindPresentBiomeData().Select(b => b.X).Min());
    public int MaxX => GetOrCalc(nameof(MaxX), () => _board.FindPresentBiomeData().Select(b => b.X).Max());
    public int Width => GetOrCalc(nameof(Width), () => MaxX - MinX + 1);

    public int MinY => GetOrCalc(nameof(MinY), () => _board.FindPresentBiomeData().Select(b => b.Y).Min());
    public int MaxY => GetOrCalc(nameof(MaxY), () => _board.FindPresentBiomeData().Select(b => b.Y).Max());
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