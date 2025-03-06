namespace LP;

public interface IUpdateContext {

    ICollection<IGameObject?> GameObjects { get; }

    public IEnumerable<IGameObject> FetchGameObjectsFollowing(IGameObject origin) {
        return GameObjects
            .OfType<IHasOrigins>()
            .Where(p => p.Origins.Contains(origin))
            .Concat(origin is IHasTargets ht ? ht.Targets : []);
    }
}