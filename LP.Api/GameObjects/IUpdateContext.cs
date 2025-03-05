namespace LP;

public interface IUpdateContext {

    ICollection<IGameObject> GameObjects { get; }

    IEnumerable<IGameObject> FetchGameObjectsFollowing(IGameObject origin);
}