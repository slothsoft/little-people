namespace LP.Constructions.Resources;

public abstract class AbstractAdjustingRecipeSource : AbstractConstruction {

    // AbstractAdjustingRecipeSource is basically just a AbstractSelectRecipeConstruction with a dynamically selected recipe

    private readonly ConstructionRecipe[] _recipes;

    public AbstractAdjustingRecipeSource(params ConstructionRecipe[] recipes) {
        _recipes = recipes;
    }

    public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        var remainingPeople = People.ToList();
        for (var i = 0; i < _recipes.Length; i++) {
            var recipe = _recipes[i];
            var peopleToDoRecipe = remainingPeople
                .Where(p => recipe.InputPeople.Length == 0 || recipe.InputPeople.All(r => p.Inventory.Any(inv => inv.Id == r)))
                .ToArray();

            if (peopleToDoRecipe.Length == 0) {
                continue;
            }

            foreach (var peop in peopleToDoRecipe) {
                var entireAvailableTime = (peop.CurrentProgress ?? 0) + peop.Count * peop.TimeLeftToSimulate!.Value;
                var resourcesToCreate = entireAvailableTime / recipe.TimeForOneExecution;
                if (resourcesToCreate > 0) {
                    foreach (var resourceCount in recipe.OutputResources) {
                        Inventory.Add(new Resource(resourceCount.Key, resourceCount.Value * (int) resourcesToCreate));
                    }
                }

                peop.CurrentProgress = entireAvailableTime % recipe.TimeForOneExecution;
            }

            remainingPeople.RemoveAll(peopleToDoRecipe.Contains);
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