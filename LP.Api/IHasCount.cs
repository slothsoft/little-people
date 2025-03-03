namespace LP;

public interface IHasCount {
    int Count { get; set; }
    bool IsSameAs(IHasCount other);
}