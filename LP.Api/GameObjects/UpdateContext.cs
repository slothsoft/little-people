namespace LP;

public class UpdateContext(ICollection<IConstruction> gameObjects) : IUpdateContext {

    public ICollection<IConstruction> GameObjects { get; } = gameObjects;
}