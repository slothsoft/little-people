namespace LP;

public interface IHasId : IHasId<string>;

public interface IHasId<TId>
    where TId : class {
    TId Id { get; }

    bool IsSameAs(IHasId<TId> other)
    {
        if (GetType() != other.GetType()) return false;
        return Id == other.Id;
    }
}