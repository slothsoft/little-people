namespace LP;

/// <summary>
/// Defines some handy shortcut methods for using the <b><tt>IConstruction</tt></b>.
/// </summary>
public static class ConstructionExtension {
    extension(IConstruction construction)
    {
        public Task UpdateSelfAsync(long timePassedInMs) {
            return construction.UpdateSelfAsync(new UpdateContext([construction], new Player()), timePassedInMs);
        }

        public void UpdateSelf(long timePassedInMs) {
            construction.UpdateSelf(new UpdateContext([construction], new Player()), timePassedInMs);
        }

        public void UpdateSelf(IUpdateContext context, long timePassedInMs) {
            construction.UpdateSelfAsync(context, timePassedInMs).Wait();
        }

        public void Update(long timePassedInMs) {
            construction.UpdateAsync(timePassedInMs).Wait();
        }

        public Task UpdateAsync(long timePassedInMs) {
            var gameObjects = new List<IConstruction> {construction};
            return gameObjects.UpdateAsync(timePassedInMs);
        }

        public void MovePeopleTo(IConstruction target) {
            target.People.MoveTo(construction.People);
        }

        public Task UpdateAsync(IUpdateContext context, long timePassedInMs) {
            return new List<IConstruction> {construction}.UpdateAsync(context, timePassedInMs);
        }
    }

    /// <param name="gameObjects"></param>
    extension(IEnumerable<IConstruction> gameObjects)
    {
        /// <summary>
        /// Updates the game objects and the people they contain. 
        /// </summary>
        /// <param name="timePassedInMs"></param>
        public void Update(long timePassedInMs) {
            gameObjects.UpdateAsync(timePassedInMs).Wait();
        }

        /// <summary>
        /// Updates the game objects and the people they contain. 
        /// </summary>
        /// <param name="timePassedInMs"></param>
        public Task UpdateAsync(long timePassedInMs) {
            // try to fetch the entire network of game objects
            var gameObjectsArray = gameObjects.ToArray();
            var gameObjectsWithOriginsAndTargets =
                gameObjectsArray.FetchOrigins()
                    .Concat(gameObjectsArray)
                    .Concat(gameObjectsArray.FetchTargets())
                    .Distinct().ToArray();

            return gameObjectsWithOriginsAndTargets.UpdateAsync(new UpdateContext(gameObjectsWithOriginsAndTargets, new Player()), timePassedInMs);
        }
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