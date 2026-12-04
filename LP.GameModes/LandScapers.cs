using LP.GameModes.Creation;

namespace LP.GameModes;

public static class LandScapers
{
    public static ILandScaper CreateNewest()
    {
        return new LandScaper_V0_2_0();
    }
}