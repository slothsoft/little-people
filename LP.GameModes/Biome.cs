using LP.Constructions.Registry;

namespace LP.GameModes;

// "Biome" is written with E in English!!!!
public record struct Biome {
    public static readonly Biome Rocky = new(nameof(Rocky).PascalCaseToKebabCase(), 0);
    public static readonly Biome Violett = new(nameof(Violett).PascalCaseToKebabCase(), 1);
    public static readonly Biome Grassy = new(nameof(Grassy).PascalCaseToKebabCase(), 2);

    public static readonly Biome CliffDummy = new(nameof(CliffDummy).PascalCaseToKebabCase(), 7);
    public static readonly Biome SeaSideDummy = new(nameof(SeaSideDummy).PascalCaseToKebabCase(), 8);
    public static readonly Biome WaterDummy = new(nameof(WaterDummy).PascalCaseToKebabCase(), 9);

    private static List<Biome>? _all;
    public static IEnumerable<Biome> All => _all ?? [];

    public string Id { get; }
    public int Ordinal { get; }

    private Biome(string id, int ordinal) {
        Id = id;
        Ordinal = ordinal;

        _all ??= [];
        _all.Add(this);
    }
}