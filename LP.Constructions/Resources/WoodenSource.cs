namespace LP.Constructions.Resources;

public class WoodenSource : AbstractAdjustingRecipeSource {
    public const long TimeForLogInMs = 3000;
    public const long TimeForHatchetLogInMs = 2000;

    public WoodenSource() : base(
        CreateRecipe(ResourceIds.IdLog, TimeForHatchetLogInMs, ResourceIds.IdHatchet),
        CreateRecipe(ResourceIds.IdLog, TimeForLogInMs)
    ) {
        ProducesInventory = [ResourceIds.IdLog];
        ConsumesInventory = [ResourceIds.IdHatchet];
    }
}