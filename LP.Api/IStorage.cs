namespace LP;

public interface IStorage<TItem> : IEnumerable<TItem>, IHasStringify
{
    public event EventHandler<StorageChangedEvent>? OnChange;

    void Add(TItem item);
    
    void AddRange(IEnumerable<TItem> elements)
    {
        foreach (var element in elements) {
            Add(element);
        }
    }
    
    void Remove(TItem item);
    
    void RemoveRange(IEnumerable<TItem> elements) {
        foreach (var element in elements) {
            Remove(element);
        }
    }
    
    int CountElements(Func<TItem, bool> predicate);
}
