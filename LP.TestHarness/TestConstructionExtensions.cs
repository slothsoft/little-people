namespace LP.TestHarness;

public static class TestConstructionExtensions
{
    extension(IConstruction construction)
    {
        public Task UpdateSelfAsync(long timePassedInMs)
        {
            return construction.UpdateSelfAsync(new TestUpdateContext([construction], new Player()), timePassedInMs);
        }

        public void UpdateSelf(long timePassedInMs)
        {
            construction.UpdateSelf(new TestUpdateContext([construction], new Player()), timePassedInMs);
        }

        public void Update(long timePassedInMs)
        {
            construction.UpdateAsync(timePassedInMs).Wait();
        }

        public Task UpdateAsync(long timePassedInMs)
        {
            var gameObjects = new List<IConstruction> { construction };
            return gameObjects.UpdateAsync(timePassedInMs);
        }
    }


    /// <param name="gameObjects"></param>
    extension(IEnumerable<IConstruction> gameObjects)
    {
        /// <summary>
        /// Updates the game objects and the people they contain. 
        /// </summary>
        /// <param name="timePassedInMs"></param>
        public void Update(long timePassedInMs)
        {
            gameObjects.UpdateAsync(timePassedInMs).Wait();
        }

        /// <summary>
        /// Updates the game objects and the people they contain. 
        /// </summary>
        /// <param name="timePassedInMs"></param>
        public Task UpdateAsync(long timePassedInMs)
        {
            // try to fetch the entire network of game objects
            var gameObjectsArray = gameObjects.ToArray();
            var gameObjectsWithOriginsAndTargets =
                gameObjectsArray.FetchOrigins()
                    .Concat(gameObjectsArray)
                    .Concat(gameObjectsArray.FetchTargets())
                    .Distinct().ToArray();

            return gameObjectsWithOriginsAndTargets.UpdateAsync(
                new TestUpdateContext(gameObjectsWithOriginsAndTargets, new Player()), timePassedInMs);
        }
    }
}