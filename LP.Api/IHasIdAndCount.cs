namespace LP;

public interface IHasIdAndCount : IHasId, IHasCount {
    bool IHasCount.IsSameAs(IHasCount other) {
        return GetType() == other.GetType() && Id == (other as IHasIdAndCount)?.Id;
    }
}