namespace LP;

public interface IHasTargets : IGameObject {
    IEnumerable<IGameObject> Targets { get; }
}