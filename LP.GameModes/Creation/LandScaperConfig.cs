namespace LP.GameModes.Creation;

public record LandScaperConfig {
    public int WidthInTiles { get; set; } = 30;
    public int HeightInTiles { get; set; } = 120;

    public int Border { get; set; } = 1;
    public int AirOnTop { get; set; } = 5;
    public Biome BaseBiome { get; set; } = Biome.Rocky;

    public string Seed = Guid.NewGuid().ToString();

    public IDictionary<TileKind, float> TileKindQuotas { get; set; } = new Dictionary<TileKind, float> {
        {TileKind.RockySpot, 0.01f},
        {TileKind.WoodySpot, 0.01f},
    };

    public IDictionary<PartOfBoard, float> PartOfBoardQuotas { get; set; } = new Dictionary<PartOfBoard, float> {
        {PartOfBoard.Cliff, 1f},
        {PartOfBoard.SeaSide, 1f},
        {PartOfBoard.Water, 1f},
    };

    public IDictionary<Biome, float> BiomeQuotas { get; set; } = new Dictionary<Biome, float> {
        {Biome.Rocky, 1f},
        {Biome.Grassy, 1f},
        {Biome.Violett, 1f},
    };
}