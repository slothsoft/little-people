namespace LP.Constructions.Resources;

public class RockySource : AbstractAdjustingRecipeSource {
    public const long TimeForStoneInMs = 1000;
    public const long TimeForBlockInMs = 2000;

    public RockySource() : base(
        CreateRecipe(ResourceIds.IdBlock, TimeForBlockInMs, ResourceIds.IdPickaxe),
        CreateRecipe(ResourceIds.IdStone, TimeForStoneInMs)
    ) {
    }
}