namespace LP;

public interface IStorage<TItem> : ICollection<TItem>, IHasStringify {

    public int CountElements() {
        return CountElements(_ => true);
    }
    public int CountElements(Func<TItem, bool> predicate);
}