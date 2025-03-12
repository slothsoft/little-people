namespace LP;

public interface IHasId : IHasId<string>;

public interface IHasId<TId>
    where TId : class {
    TId Id { get; }
    bool IsSameAs(IHasId<TId> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}