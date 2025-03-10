namespace LP;

public class SimpleUpdateContext(ICollection<IConstruction> gameObjects) : IUpdateContext {

    public ICollection<IConstruction> GameObjects { get; } = gameObjects;
}