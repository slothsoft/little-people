namespace LP;

public interface IHasCount {
    int Count { get; set; }
    bool IsSame(IHasCount other);
}