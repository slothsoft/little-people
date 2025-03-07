namespace LP.Constructions.Resources;

public class WoodenSource : AbstractResourceSource {
    public const long TimeForBranchInMs = 1000;
    public const long TimeForLogInMs = 1500;

    public WoodenSource() : base(
        new ResourceSourceRecipe(IResource.IdLog, TimeForLogInMs, IResource.IdHatchet),
        new ResourceSourceRecipe(IResource.IdBranch, TimeForBranchInMs)
    ) {
    }
}