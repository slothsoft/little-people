namespace LP.Constructions.Resources;

public class WoodenSource : AbstractResourceSource {
    public const long TimeForBranchInMs = 1000;
    public const long TimeForLogInMs = 1500;

    public WoodenSource() : base(
        new ResourceSourceRecipe(ResourceIds.IdLog, TimeForLogInMs, ResourceIds.IdHatchet),
        new ResourceSourceRecipe(ResourceIds.IdBranch, TimeForBranchInMs)
    ) {
    }
}