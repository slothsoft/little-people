using LP.Resources;

namespace LP.Constructions.Resources;

public abstract class AbstractResourceSource : AbstractConstruction {
    private readonly ResourceSourceRecipe[] _recipes;
    private readonly long[] _leftOverTimeInMs;

    public AbstractResourceSource(params ResourceSourceRecipe[] recipes) {
        _recipes = recipes;
        _leftOverTimeInMs = new long[_recipes.Length];
    }
    
    public override Task UpdateAsync(long timePassedInMs) {
        var remainingPeople = People.ToList();
        for (var i = 0; i < _recipes.Length; i++) {
            var recipe = _recipes[i];
            _leftOverTimeInMs[i] += timePassedInMs;
            var peopleToDoRecipe = remainingPeople.Where(p => recipe.ToolId == null || p.Inventory.Any(r => r.Id == recipe.ToolId)).ToArray();
            if (peopleToDoRecipe.Length == 0) {
                continue;
            }
            
            var timeForOneExecution = recipe.TimeForOneExecution / peopleToDoRecipe.Select(p => p.Count).Sum();
            (var resourcesToCreate, _leftOverTimeInMs[i]) = _leftOverTimeInMs[i].CalculateTimesToExecute(timeForOneExecution);
            if (resourcesToCreate > 0) {
                Inventory.Add(new Resource(recipe.OutputId, resourcesToCreate));
            }
            remainingPeople.RemoveAll(peopleToDoRecipe.Contains);
        }
        return Task.CompletedTask;
    }
}

public record ResourceSourceRecipe(string OutputId, long TimeForOneExecution, string? ToolId = null);