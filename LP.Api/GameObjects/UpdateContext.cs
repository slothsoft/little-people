namespace LP;

public record UpdateContext(ICollection<IConstruction> GameObjects) : IUpdateContext {

    public ICollection<IConstruction> GameObjects { get; } = GameObjects;

    public IEnumerable<IConstruction> FetchGameObjectsFollowing(IConstruction origin) {
        return GameObjects
            .OfType<IHasOrigins>()
            .Where(p => p.Origins.Contains(origin))
            .Concat(origin is IHasTargets ht ? ht.Targets : Array.Empty<IHasOrigins>());
    }
}