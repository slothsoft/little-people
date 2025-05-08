using LP.Constructions.Registry;

namespace LP.GameModes;

// "Biome" is written with E in English!!!!
public record struct Biome {
    public static readonly Biome Air = new(nameof(Air).PascalCaseToKebabCase(), -1, true);
    public static readonly Biome Rocky = new(nameof(Rocky).PascalCaseToKebabCase(), 0, true);
    public static readonly Biome Violett = new(nameof(Violett).PascalCaseToKebabCase(), 1, true);
    public static readonly Biome Grassy = new(nameof(Grassy).PascalCaseToKebabCase(), 2, true);
    public static readonly Biome Border = new(nameof(Border).PascalCaseToKebabCase(), 3, true);

    private static List<Biome>? _all;
    public static IEnumerable<Biome> All => _all ?? [];

    public string Id { get; }
    public int Ordinal { get; }

    public Biome(string id, int ordinal) : this(id, ordinal, false) {
    }

    private Biome(string id, int ordinal, bool addToAll) {
        Id = id;
        Ordinal = ordinal;

        _all ??= [];
        _all.Add(this);
    }
}