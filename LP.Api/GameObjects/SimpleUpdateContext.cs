namespace LP;

public class SimpleUpdateContext(ICollection<IGameObject> gameObjects) : IUpdateContext {

    public ICollection<IGameObject> GameObjects { get; } = gameObjects;

    public IEnumerable<IGameObject> FetchGameObjectsFollowing(IGameObject origin) {
        return GameObjects
            .OfType<IHasOrigins>()
            .Where(p => p.Origins.Contains(origin));
    }
}