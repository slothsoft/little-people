namespace LP;

public record PlacementResult(IPosition Position, bool Valid = true, PlacementResult.InvalidReason InvalidBecause = PlacementResult.InvalidReason.Unknown)
{
    public enum InvalidReason
    {
        Unknown,
        ConstructionInWay,
        WrongBiome,
        WrongKind,
        Unplaceable,
        MissingResources,
    }
}