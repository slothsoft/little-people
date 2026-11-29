namespace LP.GameModes;

public record ConstructionPlacement(IPosition Position, bool Valid = true, ConstructionPlacement.InvalidReason InvalidBecause = ConstructionPlacement.InvalidReason.Unknown)
{
    public enum InvalidReason
    {
        Unknown,
        ConstructionInWay,
        WrongBiome,
        Unplaceable,
        MissingResources,
    }
}