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
            if (hasCount.IsSame(item)) {
                hasCount.Count += item.Count;
                return;
            }
        }
        _delegate.Add(item);
    }
}