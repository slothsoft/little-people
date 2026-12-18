namespace LP.Constructions.Resources;

public class RockySource : AbstractAdjustingRecipeSource {
    public const long TimeForStoneInMs = 3000;
    public const long TimeForPickaxeStoneInMs = 2000;

    public RockySource() : base(
        CreateRecipe(ResourceIds.IdStone, TimeForPickaxeStoneInMs, ResourceIds.IdPickaxe),
        CreateRecipe(ResourceIds.IdStone, TimeForStoneInMs)
    )
    {
        ProducesInventory = [ResourceIds.IdStone];
        ConsumesInventory = [ResourceIds.IdPickaxe];
    }
}