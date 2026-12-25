namespace LP.Utils;

public static class CollectionExtensions
{
    public static float GetOrDefault<TKey>(this IDictionary<TKey, float> dict, TKey key, float defaultValue = 0f)
    {
        return dict.TryGetValue(key, out var result) ? result : defaultValue;
    }

    public static void AddRange<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, IEnumerable<KeyValuePair<TKey, TValue>> items)
    {
        foreach (var item in items)
        {
            dictionary.Add(item.Key, item.Value);
        }
    }
    
    public static void AddOrReplaceRange<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, IEnumerable<KeyValuePair<TKey, TValue>> items)
    {
        foreach (var item in items)
        {
            dictionary[item.Key] = item.Value;
        }
    }
}