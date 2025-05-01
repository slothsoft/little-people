using LP.Constructions.Registry;

namespace LP.GameModes.Creation;

public record struct PartOfBoard {
    public static readonly PartOfBoard Cliff = new(nameof(Cliff).PascalCaseToKebabCase(), Biome.Rocky, Biome.CliffDummy);
    public static readonly PartOfBoard SeaSide = new(nameof(SeaSide).PascalCaseToKebabCase(), Biome.Grassy, Biome.SeaSideDummy);
    public static readonly PartOfBoard Water = new(nameof(Water).PascalCaseToKebabCase(), Biome.Violett, Biome.WaterDummy);

    private static List<PartOfBoard>? _all;
    public static IEnumerable<PartOfBoard> All => _all ?? [];

    public string Id { get; }
    public Biome[] Biomes { get; }

    private PartOfBoard(string id, params Biome[] biomes) {
        Id = id;
        Biomes = biomes;

        _all ??= [];
        _all.Add(this);
    }
}