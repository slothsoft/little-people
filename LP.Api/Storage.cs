using System.Collections;

namespace LP;

public record Storage<TItem> : IStorage<TItem>
    where TItem : class, IHasId, IHasCount {

    private IList<TItem>? _delegate;
    int ICollection<TItem>.Count => _delegate?.Count ?? 0;
    public bool IsReadOnly => false;

    public Storage() {
        // nothing special to do
    }

    public Storage(IEnumerable<TItem> items) {
        this.AddRange(items);
    }

    public IEnumerator GetEnumerator() {
        return _delegate?.GetEnumerator() ?? Enumerable.Empty<TItem>().GetEnumerator();
    }

    IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator() {
        return _delegate?.GetEnumerator() ?? Enumerable.Empty<TItem>().GetEnumerator();
    }

    public string Stringify() {
        // the list delegate is null, but the storage sure isn't
        if (_delegate == null) return "[]";
        return _delegate.Stringify();
    }
    public int CountElements() {
        return CountElements(_ => true);
    }
    public int CountElements(Func<TItem, bool> predicate) {
        return _delegate?.Where(predicate).Select(e => e.Count).Sum() ?? 0;
    }

    public void Add(TItem item) {
        _delegate ??= new List<TItem>();
        foreach (var hasCount in _delegate) {
            if (hasCount.IsSameAs(item)) {
                hasCount.Count += item.Count;
                return;
            }
        }

        _delegate.Add(item);
    }

    public bool Remove(TItem item) {
        if (_delegate != null) {
            foreach (var hasCount in _delegate) {
                if (hasCount == item) {
                    _delegate.Remove(hasCount);
                    return true;
                }

                if (hasCount.IsSameAs(item)) {
                    hasCount.Count -= item.Count;
                    if (hasCount.Count <= 0) {
                        if (hasCount.Count < 0) {
                            Console.WriteLine($"Tried to remove too many {item.TryStringify()}");
                        }

                        _delegate.Remove(hasCount);
                    }

                    return true;
                }
            }

            Console.WriteLine($"Could not find {item.TryStringify()} to remove.");
        }

        return false;
    }

    public void Clear() {
        _delegate?.Clear();
    }
    public bool Contains(TItem item) {
        return _delegate?.Contains(item) ?? false;
    }

    public void CopyTo(TItem[] array, int arrayIndex) {
        _delegate?.CopyTo(array, arrayIndex);
    }

    public virtual bool Equals(Storage<TItem>? other) {
        if (other == null) return false;
        return Normalize(_delegate).SequenceEqual(Normalize(other._delegate));
    }

    private static IEnumerable<TItem> Normalize(IEnumerable<TItem>? e) {
        return e?.OrderBy(d => d.Id) ?? Enumerable.Empty<TItem>();
    }

    public override int GetHashCode() {
        return Normalize(_delegate).GetHashCode();
    }
}