   namespace LP.GameModes;

// "Biome" is written with E in English!!!!
public record struct Biome {
    public static readonly Biome Air = new(nameof(Air).PascalCaseToKebabCase(), -1, true)
    {
        AllowsPlacement  = false
    };
    public static readonly Biome Rocky = new(nameof(Rocky).PascalCaseToKebabCase(), 0, true);
    public static readonly Biome Violet = new(nameof(Violet).PascalCaseToKebabCase(), 1, true);
    public static readonly Biome Grassy = new(nameof(Grassy).PascalCaseToKebabCase(), 2, true);
    public static readonly Biome Border = new(nameof(Border).PascalCaseToKebabCase(), 3, true)
    {
        AllowsPlacement  = false
    };

    private static List<Biome>? _all;
    public static IEnumerable<Biome> All => _all ?? [];

    public string Id { get; }
    public int Ordinal { get; }
    public bool AllowsPlacement { get; init; } = true;
    public TileKind[] AllowedTileKinds => AllowsPlacement ? TileKind.All.ToArray() : [];

    public Biome(string id, int ordinal) : this(id, ordinal, false) {
    }

    private Biome(string id, int ordinal, bool addToAll) {
        Id = id;
        Ordinal = ordinal;

        _all ??= [];
        if (addToAll) _all.Add(this);
    }
}