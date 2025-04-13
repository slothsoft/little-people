namespace LP.Constructions.Recipes;

public class ToolMaker : AbstractSelectRecipeConstruction {
    public const long TimeForSimpleTool = 1000;

    public ToolMaker() : base(
        CreateSimpleRecipe(ResourceIds.IdHatchet, TimeForSimpleTool),
        CreateSimpleRecipe(ResourceIds.IdPickaxe, TimeForSimpleTool)
    ) {
    }

    public static ConstructionRecipe CreateSimpleRecipe(string outputId, long timeForOneExecution) {
        return new ConstructionRecipe(
            inputResources: new Dictionary<string, int> {
                {ResourceIds.IdBranch, 1},
                {ResourceIds.IdStone, 1},
            },
            timeForOneExecution: timeForOneExecution,
            outputResources: new Dictionary<string, int> {
                {outputId, 1},
            }
        );
    }
}