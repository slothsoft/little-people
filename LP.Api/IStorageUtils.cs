namespace LP;

public static class StorageUtils {
    public static string Stringify<TElement>(this IEnumerable<TElement>? elements, string separator = ",") {
        return elements.Stringify(TryStringify, separator);
    }

    public static string Stringify<TElement>(this IEnumerable<TElement>? elements, Func<TElement, string> stringify, string separator = ",") {
        if (elements == null) {
            return "null";
        }

        return "[" + string.Join(separator, elements.Select(stringify).Order()) + "]";
    }

    public static string TryStringify<TElement>(this TElement? element) {
        return (element as IHasStringify)?.Stringify() ?? element?.ToString() ?? element?.GetType().Name ?? "???";
    }

    public static void AddRange<TElement>(this IStorage<TElement> storage, IEnumerable<TElement> elements) {
        foreach (var element in elements) {
            storage.Add(element);
        }
    }

    public static void AddRange<TElement>(this IStorage<TElement> storage, params TElement[] elements) {
        foreach (var element in elements) {
            storage.Add(element);
        }
    }

    public static void RemoveRange<TElement>(this IStorage<TElement> storage, IEnumerable<TElement> elements) {
        foreach (var element in elements) {
            storage.Remove(element);
        }
    }

    public static void RemoveRange<TElement>(this IStorage<TElement> storage, params TElement[] elements) {
        foreach (var element in elements) {
            storage.Remove(element);
        }
    }
}