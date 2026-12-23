using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace LP.GodotGame.Utils;

public class FallbackResolver<TElement> : IDictionary<string, TElement>
{
    public readonly IDictionary<string, string> Fallbacks = new Dictionary<string, string>();
    private readonly IDictionary<string, TElement> _elements = new Dictionary<string, TElement>();
    
    public TElement this[string key]
    {
        get => _elements[FallbackKeyIfNecessary(key)];
        set => _elements[key] = value;
    }
    public bool IsReadOnly => false;

    public ICollection<string> Keys => AllSpecifiedKeys().ToHashSet();
    public int Count => AllSpecifiedKeys().Count();
    public ICollection<TElement> Values => _elements.Values;

    public void Add(string key, TElement value) =>  _elements.Add(key, value);
    public void Add(KeyValuePair<string, TElement> item) => _elements.Add(item);
    public bool Remove(KeyValuePair<string, TElement> item) => _elements.Remove(item);
    public bool Remove(string key) =>  _elements.Remove(key);
    public void Clear() => _elements.Clear();
    public bool ContainsKey(string key) => _elements.ContainsKey(FallbackKeyIfNecessary(key));
    public bool TryGetValue(string key, [MaybeNullWhen(false)] out TElement value) => _elements.TryGetValue(FallbackKeyIfNecessary(key), out value);

    private string FallbackKeyIfNecessary(string initialKey)
    {
        var result = initialKey;
        while (result != null && !_elements.ContainsKey(result))
        {
            Fallbacks.TryGetValue(result, out result);
        }
        // if we cycled all fallbacks we can use the initial key for exceptions etc.
        return result ?? initialKey;
    }

    private IEnumerable<string> AllSpecifiedKeys() => _elements.Keys.SelectMany(SpecifiedKeys).Distinct();
    
    private IEnumerable<string> SpecifiedKeys(string initialKey)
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

    public IEnumerator<KeyValuePair<string, TElement>> GetEnumerator()
    {
        foreach (var key in AllSpecifiedKeys())
        {
            yield return new KeyValuePair<string, TElement>(key, this[key]);
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Contains(KeyValuePair<string, TElement> item)
    {
        return TryGetValue(item.Key, out var value)
               && EqualityComparer<TElement>.Default.Equals(value, item.Value);
    }

    public void CopyTo(KeyValuePair<string, TElement>[] array, int arrayIndex)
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