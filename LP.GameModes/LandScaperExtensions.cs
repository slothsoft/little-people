namespace LP.GameModes;

public static class LandScaperExtensions
{
    public static TBoard CreateBoard<TBoard>(this ILandScaper landScaper, LandScaperConfig config) 
        where TBoard : AbstractBoard, new()
    {
        var data = landScaper.CreateBiomeMap(config);
        return new TBoard
        {
            Biomes = data.Biomes,
            TileKinds =  data.TileKinds,
        };
    }
}