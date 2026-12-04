namespace LP.GameModes;

public interface ILandScaper{
    IDictionary<TilePosition, Biome> CreateBiomeMap(LandScaperConfig config);
}