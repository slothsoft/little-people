namespace LP;

public record UpdateContext(IEnumerable<IConstruction> GameObjects, IPlayer Player) : IUpdateContext {
    public IEnumerable<IConstruction> GameObjects { get; } = GameObjects;
    public IPlayer Player { get; } = Player;
    public bool AllowPeopsMerge => true;
}