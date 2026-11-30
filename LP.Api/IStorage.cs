namespace LP;

public interface IStorage<TItem> : IEnumerable<TItem>, IHasStringify
{   
    void Add(TItem item);
    void Remove(TItem item);
    int CountElements(Func<TItem, bool> predicate);
}