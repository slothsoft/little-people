using LP.Constructions.Registry;

namespace LP.GameModes.Creation;

public record struct PartOfBoard {
    public static readonly PartOfBoard AirOnTop = new(nameof(AirOnTop).PascalCaseToKebabCase(), 0, Biome.Air);
    public static readonly PartOfBoard Cliff = new(nameof(Cliff).PascalCaseToKebabCase(), 100, true, Biome.Rocky);
    public static readonly PartOfBoard SeaSide = new(nameof(SeaSide).PascalCaseToKebabCase(), 200, true, Biome.Grassy);
    public static readonly PartOfBoard Water = new(nameof(Water).PascalCaseToKebabCase(), 300, true, Biome.Violett);

    private static List<PartOfBoard>? _all;
    public static IEnumerable<PartOfBoard> All => _all ?? [];

    public string Id { get; }
    public Biome[] Biomes { get; }
    public int Order { get; } // small on top, big on bottom

    public PartOfBoard(string id, int order, params Biome[] biomes) : this(id, order, false, biomes) {
    }

    private PartOfBoard(string id, int order, bool addToAll, params Biome[] biomes) {
        Id = id;
        Biomes = biomes;
        Order = order;

        if (addToAll) {
            _all ??= [];
            _all.Add(this);
        }
    }
}