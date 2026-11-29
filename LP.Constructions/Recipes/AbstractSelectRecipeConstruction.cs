namespace LP.Constructions.Recipes;

public abstract class AbstractSelectRecipeConstruction : AbstractConstruction {
    internal readonly ConstructionRecipe[] Recipes;

    public AbstractSelectRecipeConstruction(params ConstructionRecipe[] recipes) {
        Recipes = recipes;
    }

    public int SelectedRecipeIndex { get; set; }

    public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        var recipe = Recipes[SelectedRecipeIndex];
        var peopleToDoRecipe = People
            .Where(p => recipe.InputPeople.Length == 0 || recipe.InputPeople.All(r => p.Inventory.Any(inv => inv.Id == r)))
            .ToArray();

        if (peopleToDoRecipe.Length == 0) {
            return Task.CompletedTask;
        }

        foreach (var peop in peopleToDoRecipe) {
            var entireAvailableTime = (peop.CurrentProgress ?? 0) + peop.Count * peop.TimeLeftToSimulate!.Value;
            var timeForCreationOfXResources = entireAvailableTime / recipe.TimeForOneExecution;
            if (timeForCreationOfXResources <= 0) {
                peop.CurrentProgress = entireAvailableTime % recipe.TimeForOneExecution;
                continue;
            }

            // calculate based on the input resources, how many of the resources can be created
            var resourcesCount = timeForCreationOfXResources;
            foreach (var inputResource in recipe.InputResources) {
                resourcesCount = Math.Min(resourcesCount, Inventory.CountElements(inputResource.Key) / inputResource.Value);
            }

            if (resourcesCount <= 0) {
                peop.CurrentProgress = 0;
                continue; // if there are no input resources, the process won't change
            }

            // remove input resources
            foreach (var inputResource in recipe.InputResources) {
                Inventory.RemoveById(inputResource.Key, (int) (resourcesCount * inputResource.Value));
            }

            // add output resources
            foreach (var resourceCount in recipe.OutputResources) {
                Inventory.Add(new Resource(resourceCount.Key, resourceCount.Value * (int) resourcesCount));
            }

            peop.CurrentProgress = entireAvailableTime % recipe.TimeForOneExecution;
        }

        return Task.CompletedTask;
    }

    public static ConstructionRecipe CreateRecipe(string outputId, long timeForOneExecution, string? toolId = null) {
        return ConstructionRecipe.Simple(
            inputPeop: toolId,
            outputResource: outputId,
            timeForOneExecution: timeForOneExecution
        );
    }
}