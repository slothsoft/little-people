namespace LP;

public interface IHasId {
    string Id { get; }
    bool IsSameAs(IHasCount other) {
        return GetType() == other.GetType() && Id == (other as IHasIdAndCount)?.Id;
    }
}