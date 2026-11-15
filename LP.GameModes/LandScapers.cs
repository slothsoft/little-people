using LP.GameModes.Classic;
using LP.GameModes.Creation;
using LP.GameModes.Tumble;

namespace LP.GameModes;

public static class LandScapers
{
    public static ILandScaper<ClassicBoard> CreateNewestClassic()
    {
        return new LandScaper_V0_2_0<ClassicBoard, IConstruction>();
    }

    public static ILandScaper<TumbleBoard> CreateNewestTumble()
    {
        return new LandScaper_V0_2_0<TumbleBoard, TumbleInfo>();
    }
}