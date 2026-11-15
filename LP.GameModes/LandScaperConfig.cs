using LP.GameModes.Creation;

namespace LP.GameModes;

public record LandScaperConfig {
    public int WidthInTiles { get; set; } = 30;
    public int HeightInTiles { get; set; } = 120;

    public Biome BorderBiome { get; set; } = Biome.Border;
    public int Border { get; set; } = 1;
    public int AirOnTop { get; set; } = 5;

    public int BiomeWidth { get; set; } = 7;
    public int BiomeHeight { get; set; } = 7;

    public string Seed = Guid.NewGuid().ToString();
    public bool SimplifyAfter { get; set; } = true;

    public IDictionary<TileKind, float> TileKindQuotas { get; set; } = new Dictionary<TileKind, float> {
        {TileKind.RockySpot, 0.01f},
        {TileKind.WoodySpot, 0.01f},
    };

    public IDictionary<PartOfBoard, float> PartOfBoardQuotas { get; set; } = new Dictionary<PartOfBoard, float> {
        {PartOfBoard.AirOnTop, 0f},
        {PartOfBoard.Cliff, 1f},
        {PartOfBoard.SeaSide, 1f},
        {PartOfBoard.Water, 1f},
    };

    private IDictionary<Biome, float>? _biomeQuotas { get; set; }

    public IDictionary<Biome, float> BiomeQuotas {
        get => _biomeQuotas ?? PartOfBoardQuotas.SelectMany(p => p.Key.Biomes).Distinct().ToDictionary(b => b, _ => 1f);
        set => _biomeQuotas = value;
    }
}