using LP.Constructions.Registry;

namespace LP.GameModes;

// "Biome" is written with E in English, but it's too late now.
public struct Biom {
    public static readonly Biom Rocky = new(nameof(Rocky).PascalCaseToKebabCase(), 0);
    public static readonly Biom Violett = new(nameof(Violett).PascalCaseToKebabCase(), 1);
    public static readonly Biom Grassy = new(nameof(Grassy).PascalCaseToKebabCase(), 2);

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