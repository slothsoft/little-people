using LP.Resources;

namespace LP.Constructions.Resources;

public class WoodenSource : AbstractResourceSource {
    public const long TimeToForBranchInMs = 1000;
    public const long TimeToForLogInMs = 1500;

    public WoodenSource() : base(
        new ResourceSourceRecipe(IResource.IdLog, TimeToForLogInMs, IResource.IdHatchet),
        new ResourceSourceRecipe(IResource.IdBranch, TimeToForBranchInMs)
    ) {}
}