using System.Collections;

namespace LP;

public class Storage<TItem> : IEnumerable<TItem>
    where TItem: class, IHasCount
{
    public static explicit operator Storage<TItem>(TItem resource) => [resource];
    
    private IList<TItem>? _delegate;
    
    public int Count() => _delegate?.Count ?? 0;
    public IEnumerator GetEnumerator() => _delegate?.GetEnumerator() ?? Enumerable.Empty<TItem>().GetEnumerator();
    IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator() => _delegate?.GetEnumerator() ?? Enumerable.Empty<TItem>().GetEnumerator();
    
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
    
    public void Remove(TItem item) {
        if (_delegate != null) {
            foreach (var hasCount in _delegate) {
                if (hasCount.IsSameAs(item)) {
                    hasCount.Count -= item.Count;
                    if (hasCount.Count <= 0) {
                        if (hasCount.Count < 0) {
                            Console.WriteLine($"Tried to remove too many {item}");
                        }
                        _delegate.Remove(hasCount);
                    }
                    return;
                }
            }
            Console.WriteLine($"Could not find {item} to remove.");
        }
    }
}