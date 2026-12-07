namespace LP.GameModes;

public interface ILandScaper {
    BoardData CreateBiomeMap(LandScaperConfig config);
}

public record BoardData(IDictionary<TilePosition, Biome>? Biomes = null, IDictionary<TilePosition, TileKind>? TileKinds = null)
{
    public IDictionary<TilePosition, Biome> Biomes { get; } = Biomes ?? new Dictionary<TilePosition, Biome>();
    public IDictionary<TilePosition, TileKind> TileKinds { get; } = TileKinds ?? new Dictionary<TilePosition, TileKind>();
}