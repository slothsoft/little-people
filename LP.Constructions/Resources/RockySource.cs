using LP.Resources;

namespace LP.Constructions.Resources;

public class RockySource : AbstractResourceSource {
    public const long TimeToForStoneInMs = 1000;
    public const long TimeToForBlockInMs = 2000;

    public RockySource() : base(
        new ResourceSourceRecipe(IResource.IdBlock, TimeToForBlockInMs, IResource.IdPickaxe),
        new ResourceSourceRecipe(IResource.IdStone, TimeToForStoneInMs)
    ) {}
}