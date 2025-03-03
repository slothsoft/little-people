namespace LP;

public interface IStorage<TItem> : IEnumerable<TItem>, IHasStringify {

    public int CountElements() {
        return CountElements(_ => true);
    }

    public int CountElements(Func<TItem, bool> predicate);

    public int Count();
    public void Add(TItem item);
    public void Remove(TItem item);
}