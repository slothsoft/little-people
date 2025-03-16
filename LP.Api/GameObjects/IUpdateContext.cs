namespace LP;

public interface IUpdateContext {

    ICollection<IConstruction> GameObjects { get; }

    IEnumerable<IConstruction> FetchGameObjectsFollowing(IConstruction origin);
}