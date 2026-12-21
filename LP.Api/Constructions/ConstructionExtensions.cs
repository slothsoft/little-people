namespace LP;

/// <summary>
/// Defines some handy shortcut methods for using the <b><tt>IConstruction</tt></b>.
/// </summary>
public static class ConstructionExtensions {
    extension(IConstruction construction)
    {
        public void UpdateSelf(IUpdateContext context, long timePassedInMs) {
            construction.UpdateSelfAsync(context, timePassedInMs).Wait();
        }

        public void MovePeopleTo(IConstruction target) {
            target.People.MoveTo(construction.People);
        }

        public Task UpdateAsync(IUpdateContext context, long timePassedInMs) {
            return new List<IConstruction> {construction}.UpdateAsync(context, timePassedInMs);
        }
    }

    public static async Task UpdateAsync(this ICollection<IConstruction> gameObjects, IUpdateContext context, long timePassedInMs) {
        // update the time of all the slidables 
        foreach (var slidable in gameObjects.FetchPeople().OfType<ISlidable>().Concat(gameObjects.FetchInventory()).Distinct()) {
            slidable.TimeLeftToSimulate = timePassedInMs;

            if (slidable is IGameObject gameObject)
            {
                // Peops are updated here, so they have only their actual work time left
                await gameObject.UpdateSelfAsync(context, timePassedInMs);
            }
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

    extension(IEnumerable<IConstruction> gameObjects)
    {
        public IEnumerable<IConstruction> FetchGameObjectsFollowing(IConstruction origin) {
            return gameObjects
                .OfType<IHasOrigins>()
                .Where(p => p.Origins.Contains(origin))
                .Concat(origin is IHasTargets ht ? ht.Targets : Array.Empty<IHasOrigins>());
        }

        public IEnumerable<IPeop> FetchPeople() {
            return gameObjects.SelectMany(p => p.People);
        }

        public IEnumerable<IResource> FetchInventory() {
            return gameObjects.SelectMany(p => p.Inventory);
        }

        public IEnumerable<IConstruction> FetchOrigins() {
            return gameObjects
                .OfType<IHasOrigins>()
                .SelectMany(p => p.Origins)
                .SelectMany(o => o is IHasOrigins has ? has.Origins : [o]);
        }

        public IEnumerable<IConstruction> FetchTargets() {
            return gameObjects
                .OfType<IHasTargets>()
                .SelectMany(p => p.Targets)
                .SelectMany(o => o is IHasTargets has ? has.Targets : [o]);
        }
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