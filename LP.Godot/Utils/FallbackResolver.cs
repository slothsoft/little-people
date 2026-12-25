using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace LP.GodotGame.Utils;

public class FallbackResolver<TKey, TElement> : IDictionary<TKey, TElement> where TKey : notnull
{
    public IDictionary<TKey, TKey> Fallbacks { get; set; } = new Dictionary<TKey, TKey>();
    private readonly IDictionary<TKey, TElement> _elements = new Dictionary<TKey, TElement>();
    
    public TElement this[TKey key]
    {
        get => _elements[FallbackKeyIfNecessary(key)];
        set => _elements[key] = value;
    }
    public bool IsReadOnly => false;

    public ICollection<TKey> Keys => AllSpecifiedKeys().ToHashSet();
    public int Count => AllSpecifiedKeys().Count();
    public ICollection<TElement> Values => _elements.Values;

    public void Add(TKey key, TElement value) =>  _elements.Add(key, value);
    public void Add(KeyValuePair<TKey, TElement> item) => _elements.Add(item);
    public bool Remove(KeyValuePair<TKey, TElement> item) => _elements.Remove(item);
    public bool Remove(TKey key) =>  _elements.Remove(key);
    public void Clear() => _elements.Clear();
    public bool ContainsKey(TKey key) => _elements.ContainsKey(FallbackKeyIfNecessary(key));
    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TElement value) => _elements.TryGetValue(FallbackKeyIfNecessary(key), out value);

    private TKey FallbackKeyIfNecessary(TKey initialKey)
    {
        var result = initialKey;
        while (result != null && !_elements.ContainsKey(result))
        {
            Fallbacks.TryGetValue(result, out result);
        }
        // if we cycled all fallbacks we can use the initial key for exceptions etc.
        return result ?? initialKey;
    }

    private IEnumerable<TKey> AllSpecifiedKeys() => _elements.Keys.SelectMany(SpecifiedKeys).Distinct();
    
    private IEnumerable<TKey> SpecifiedKeys(TKey initialKey)
    {
        yield return initialKey;
        
        foreach (var (specified, fallback) in Fallbacks)
        {
            if (fallback.Equals(initialKey))
            {
                foreach (var moreSpecified in SpecifiedKeys(specified))
                {
                    yield return moreSpecified;
                }
            }
        }
    }

    public IEnumerator<KeyValuePair<TKey, TElement>> GetEnumerator()
    {
        foreach (var key in AllSpecifiedKeys())
        {
            yield return new KeyValuePair<TKey, TElement>(key, this[key]);
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Contains(KeyValuePair<TKey, TElement> item)
    {
        return TryGetValue(item.Key, out var value)
               && EqualityComparer<TElement>.Default.Equals(value, item.Value);
    }

    public void CopyTo(KeyValuePair<TKey, TElement>[] array, int arrayIndex)
    {
        ArgumentNullException.ThrowIfNull(array);

        if (arrayIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(arrayIndex));
        }

        if (arrayIndex > array.Length)
        {
            throw new ArgumentException("Index exceeds array length.", nameof(arrayIndex));
        }

        if (array.Length - arrayIndex < Count)
        {
            throw new ArgumentException("The destination array is not large enough.", nameof(array));
        }

        foreach (var item in this)
        {
            array[arrayIndex++] = item;
        }
    }
}