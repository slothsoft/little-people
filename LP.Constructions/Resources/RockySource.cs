namespace LP.Constructions.Resources;

public class RockySource : AbstractResourceSource {
    public const long TimeForStoneInMs = 1000;
    public const long TimeForBlockInMs = 2000;

    public RockySource() : base(
        new ResourceSourceRecipe(IResource.IdBlock, TimeForBlockInMs, IResource.IdPickaxe),
        new ResourceSourceRecipe(IResource.IdStone, TimeForStoneInMs)
    ) {
    }
}