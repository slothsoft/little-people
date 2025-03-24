using LP.Constructions.Registry;

namespace LP.GameModes;

public struct TileKind {
    public static readonly TileKind Nothing = new(nameof(Nothing).PascalCaseToKebabCase(), 0);

    private static List<TileKind>? _all;
    public static IEnumerable<TileKind> All => _all ?? [];

    public string Id { get; }
    public int Ordinal { get; }

    private TileKind(string id, int ordinal) {
        Id = id;
        Ordinal = ordinal;

        _all ??= [];
        _all.Add(this);
    }
}