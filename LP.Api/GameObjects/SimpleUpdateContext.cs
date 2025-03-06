namespace LP;

public class SimpleUpdateContext(ICollection<IGameObject?> gameObjects) : IUpdateContext {

    public ICollection<IGameObject?> GameObjects { get; } = gameObjects;
}