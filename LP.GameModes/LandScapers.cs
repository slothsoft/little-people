using LP.GameModes.Creation;

namespace LP.GameModes;

public static class LandScapers
{
    public static ILandScaper<TBoard> CreateNewest<TBoard>()
        where TBoard : AbstractBoard, new() 
    {
        return new LandScaper_V0_2_0<TBoard>();
    }
}