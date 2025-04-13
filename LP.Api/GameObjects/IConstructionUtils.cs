namespace LP;

public static class ConstructionUtils {
    public static Task UpdateSelfAsync(this IConstruction construction, long timePassedInMs) {
        return construction.UpdateSelfAsync(new UpdateContext([construction], new Player()), timePassedInMs);
    }

    public static void UpdateSelf(this IConstruction construction, long timePassedInMs) {
        construction.UpdateSelf(new UpdateContext([construction], new Player()), timePassedInMs);
    }

    public static void UpdateSelf(this IConstruction construction, IUpdateContext context, long timePassedInMs) {
        construction.UpdateSelfAsync(context, timePassedInMs).Wait();
    }

    public static void Update(this IConstruction construction, long timePassedInMs) {
        construction.UpdateAsync(timePassedInMs).Wait();
    }

    public static Task UpdateAsync(this IConstruction construction, long timePassedInMs) {
        var gameObjects = new List<IConstruction> {construction};
        return gameObjects.UpdateAsync(timePassedInMs);
    }

    /// <summary>
    /// Updates the game objects and the people they contain. 
    /// </summary>
    /// <param name="gameObjects"></param>
    /// <param name="timePassedInMs"></param>
    public static void Update(this IEnumerable<IConstruction> gameObjects, long timePassedInMs) {
        gameObjects.UpdateAsync(timePassedInMs).Wait();
    }

    /// <summary>
    /// Updates the game objects and the people they contain. 
    /// </summary>
    /// <param name="gameObjects"></param>
    /// <param name="timePassedInMs"></param>
    public static Task UpdateAsync(this IEnumerable<IConstruction> gameObjects, long timePassedInMs) {
        // try to fetch the entire network of game objects
        var gameObjectsArray = gameObjects.ToArray();
        var gameObjectsWithOriginsAndTargets =
            gameObjectsArray.FetchOrigins()
                .Concat(gameObjectsArray)
                .Concat(gameObjectsArray.FetchTargets())
                .Distinct().ToArray();

        return gameObjectsWithOriginsAndTargets.UpdateAsync(new UpdateContext(gameObjectsWithOriginsAndTargets, new Player()), timePassedInMs);
    }

    public static Task UpdateAsync(this IConstruction gameObject, IUpdateContext context, long timePassedInMs) {
        return new List<IConstruction> {gameObject}.UpdateAsync(context, timePassedInMs);
    }

    public static async Task UpdateAsync(this ICollection<IConstruction> gameObjects, IUpdateContext context, long timePassedInMs) {
        // update the time of all the slidables 
        foreach (var slidable in gameObjects.FetchPeople().OfType<ISlidable>().Concat(gameObjects.FetchInventory())) {
            slidable.TimeLeftToSimulate = timePassedInMs;
        }

        // now update all game objects themselves
        foreach (var gameObject in gameObjects) {
            await gameObject.UpdateSelfAsync(context, timePassedInMs);
        }

        // reset time of all people
        foreach (var slidable in gameObjects.FetchPeople().OfType<ISlidable>().Concat(gameObjects.FetchInventory())) {
            slidable.TimeLeftToSimulate = null;
        }

        // merge inventories and people to remove unused objects
        foreach (var gameObject in gameObjects) {
            gameObject.Inventory.Merge();
            gameObject.People.Merge();
        }
    }

    public static IEnumerable<IConstruction> FetchGameObjectsFollowing(this IEnumerable<IConstruction> gameObjects, IConstruction origin) {
        return gameObjects
            .OfType<IHasOrigins>()
            .Where(p => p.Origins.Contains(origin))
            .Concat(origin is IHasTargets ht ? ht.Targets : Array.Empty<IHasOrigins>());
    }

    public static IEnumerable<IPeop> FetchPeople(this IEnumerable<IConstruction> gameObjects) {
        return gameObjects.SelectMany(p => p.People);
    }

    public static IEnumerable<IResource> FetchInventory(this IEnumerable<IConstruction> gameObjects) {
        return gameObjects.SelectMany(p => p.Inventory);
    }

    public static IEnumerable<IConstruction> FetchOrigins(this IEnumerable<IConstruction> gameObjects) {
        return gameObjects
            .OfType<IHasOrigins>()
            .SelectMany(p => p.Origins)
            .SelectMany(o => o is IHasOrigins has ? has.Origins : [o]);
    }

    public static IEnumerable<IConstruction> FetchTargets(this IEnumerable<IConstruction> gameObjects) {
        return gameObjects
            .OfType<IHasTargets>()
            .SelectMany(p => p.Targets)
            .SelectMany(o => o is IHasTargets has ? has.Targets : [o]);
    }

    public static void MovePeopleTo(this IConstruction origin, IConstruction target) {
        target.People.MoveTo(origin.People);
    }

    public static void MoveTo<TValue>(this IStorage<TValue> origin, IStorage<TValue> target)
        where TValue : class, ISlidable {
        foreach (var value in origin) {
            value.CurrentProgress = 0;
            target.Add(value);
        }

        origin.Clear();
    }
}