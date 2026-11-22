namespace LP.Constructions.Resources;

public class WoodenSource : AbstractAdjustingRecipeSource {
    public const long TimeForBranchInMs = 1000;
    public const long TimeForLogInMs = 1500;

    public WoodenSource() : base(
        CreateRecipe(ResourceIds.IdLog, TimeForLogInMs, ResourceIds.IdHatchet),
        CreateRecipe(ResourceIds.IdBranch, TimeForBranchInMs)
    ) {
    }
}