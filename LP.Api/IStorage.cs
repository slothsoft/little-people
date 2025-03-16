namespace LP;

public interface IStorage<TItem> : ICollection<TItem>, IHasStringify {
    int CountElements();
    int CountElements(Func<TItem, bool> predicate);
}