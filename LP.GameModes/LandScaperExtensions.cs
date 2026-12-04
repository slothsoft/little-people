namespace LP.GameModes;

public static class LandScaperExtensions
{
    public static TBoard CreateBoard<TBoard>(this ILandScaper landScaper, LandScaperConfig config) 
        where TBoard : AbstractBoard, new()
    {
        return new TBoard
        {
            Biomes = landScaper.CreateBiomeMap(config),
        };
    }
}