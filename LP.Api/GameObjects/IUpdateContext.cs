namespace LP;

public interface IUpdateContext {

    ICollection<IConstruction> GameObjects { get; }

    public IEnumerable<IConstruction> FetchGameObjectsFollowing(IConstruction origin) {
        return GameObjects
            .OfType<IHasOrigins>()
            .Where(p => p.Origins.Contains(origin))
            .Concat(origin is IHasTargets ht ? ht.Targets : []);
    }
}