using System.Collections;
using LP.Utils;

namespace LP;

public record Storage<TItem> : IStorage<TItem>
    where TItem : class, IHasId, IHasCount {

    private readonly IList<TItem> _delegate = new List<TItem>();

    public Storage() {
        // nothing special to do
    }

    public Storage(IEnumerable<TItem> items) {
        this.AddRange(items);
    }

    public IEnumerator GetEnumerator() {
        return _delegate.GetEnumerator();
    }

    IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator() {
        return _delegate.GetEnumerator();
    }

    public string Stringify() {
        return _delegate.Stringify();
    }

    public int CountElements(Func<TItem, bool> predicate) {
        return _delegate?.Where(predicate).Select(e => e.Count).Sum() ?? 0;
    }

    public void Add(TItem item) {
        foreach (var hasCount in _delegate) {
            if (hasCount.IsSameAs(item)) {
                hasCount.Count += item.Count;
                return;
            }
        }

        _delegate.Add(item);
    }

    public void Remove(TItem item) {
        foreach (var hasCount in _delegate) {
            if (hasCount == item) {
                _delegate.Remove(hasCount);
                return;
            }

            if (hasCount.IsSameAs(item)) {
                hasCount.Count -= item.Count;
                if (hasCount.Count <= 0) {
                    if (hasCount.Count < 0) {
                        Loggers.Instance.Error($"Tried to remove too many {item.TryStringify()}");
                    }

                    _delegate.Remove(hasCount);
                }

                return;
            }
        }

        Loggers.Instance.Warning($"Could not find {item.TryStringify()} to remove.");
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

    public override string ToString() {
        return $"Storage[{string.Join(", ", Normalize(_delegate).Select(d => d.TryStringify()))}]";
    }
}