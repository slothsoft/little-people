using LP.Constructions.Registry;

namespace LP.GameModes;

public struct Biom {
    public static readonly Biom Rocky = new(nameof(Rocky).PascalCaseToKebabCase(), 0);

    private static List<Biom>? _all;
    public static IEnumerable<Biom> All => _all ?? [];

    public string Id { get; }
    public int Ordinal { get; }

    private Biom(string id, int ordinal) {
        Id = id;
        Ordinal = ordinal;

        _all ??= [];
        _all.Add(this);
    }
}