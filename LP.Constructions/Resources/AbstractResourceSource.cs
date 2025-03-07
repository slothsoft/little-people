namespace LP.Constructions.Resources;

public abstract class AbstractResourceSource : AbstractConstruction {
    private readonly ResourceSourceRecipe[] _recipes;

    public AbstractResourceSource(params ResourceSourceRecipe[] recipes) {
        _recipes = recipes;
    }

    public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        var remainingPeople = People.ToList();
        for (var i = 0; i < _recipes.Length; i++) {
            var recipe = _recipes[i];
            var peopleToDoRecipe = remainingPeople.Where(p => recipe.ToolId == null || p.Inventory.Any(r => r.Id == recipe.ToolId)).ToArray();
            if (peopleToDoRecipe.Length == 0) {
                continue;
            }

            var entireAvailableTime = peopleToDoRecipe.Select(p => (p.CurrentProgress ?? 0) + p.Count * p.TimeLeftToSimulate).Sum()!.Value;
            var resourcesToCreate = entireAvailableTime / recipe.TimeForOneExecution;
            if (resourcesToCreate > 0) {
                Inventory.Add(new Resource(recipe.OutputId, (int) resourcesToCreate));
            }

            foreach (var peop in peopleToDoRecipe)
            {
                peop.CurrentProgress = ((peop.CurrentProgress ?? 0) + peop.TimeLeftToSimulate) % recipe.TimeForOneExecution;
            }
            remainingPeople.RemoveAll(peopleToDoRecipe.Contains);
        }

        return Task.CompletedTask;
    }
}

public record ResourceSourceRecipe(string OutputId, long TimeForOneExecution, string? ToolId = null);