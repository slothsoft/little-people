using System.Collections;

namespace LP;

public class Storage<TItem> : IStorage<TItem>
    where TItem : class, IHasCount {
    private IList<TItem>? _delegate;

    public IEnumerator GetEnumerator() {
        return _delegate?.GetEnumerator() ?? Enumerable.Empty<TItem>().GetEnumerator();
    }

    IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator() {
        return _delegate?.GetEnumerator() ?? Enumerable.Empty<TItem>().GetEnumerator();
    }

    public string Stringify() {
        return _delegate.Stringify();
    }
    public int Count() {
        return _delegate?.Count ?? 0;
    }

    public int CountElements(Func<TItem, bool> predicate) {
        return _delegate?.Where(predicate).Select(e => e.Count).Sum() ?? 0;
    }

    public void Add(TItem item) {
        _delegate ??= new List<TItem>();
        foreach (var hasCount in _delegate)
            if (hasCount.IsSameAs(item)) {
                hasCount.Count += item.Count;
                return;
            }

        _delegate.Add(item);
    }

    public void Remove(TItem item) {
        if (_delegate != null) {
            foreach (var hasCount in _delegate) {
                if (hasCount == item) {
                    _delegate.Remove(hasCount);
                    return;
                }

                if (hasCount.IsSameAs(item)) {
                    hasCount.Count -= item.Count;
                    if (hasCount.Count <= 0) {
                        if (hasCount.Count < 0) {
                            Console.WriteLine($"Tried to remove too many {item.TryStringify()}");
                        }

                        _delegate.Remove(hasCount);
                    }

                    return;
                }
            }

            Console.WriteLine($"Could not find {item.TryStringify()} to remove.");
        }
    }
}