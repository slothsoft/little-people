using LP.Constructions.Registry;

namespace LP.GameModes;

public record struct TileKind {
    public static readonly TileKind Nothing = new(nameof(Nothing).PascalCaseToKebabCase(), 0);
    public static readonly TileKind WoodySpot = new(nameof(WoodySpot).PascalCaseToKebabCase(), 1);
    public static readonly TileKind RockySpot = new(nameof(RockySpot).PascalCaseToKebabCase(), 2);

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