namespace LP.Constructions.Resources;

public class RockySource : AbstractResourceSource {
    public const long TimeForStoneInMs = 1000;
    public const long TimeForBlockInMs = 2000;

    public RockySource() : base(
        new ResourceSourceRecipe(ResourceIds.IdBlock, TimeForBlockInMs, ResourceIds.IdPickaxe),
        new ResourceSourceRecipe(ResourceIds.IdStone, TimeForStoneInMs)
    ) {
    }
}