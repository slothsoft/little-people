namespace LP;

public interface IHasOrigins : IGameObject {
    IEnumerable<IGameObject> Origins { get; }
}