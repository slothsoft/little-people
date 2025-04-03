namespace LP;

public static class StorageUtils {
    public static int CountElements<TItem>(this IStorage<TItem> storage) {
        return storage.CountElements(_ => true);
    }

    public static void Clear<TItem>(this IStorage<TItem> storage) {
        storage.RemoveRange(storage.ToArray());
    }

    public static string Stringify<TElement>(this IEnumerable<TElement>? elements, string separator = ",") {
        return elements.Stringify(TryStringify, separator);
    }

    public static string Stringify<TElement>(this IEnumerable<TElement>? elements, Func<TElement, string> stringify, string separator = ",") {
        if (elements == null) {
            return "null";
        }

        return "[" + string.Join(separator, elements.Select(stringify).OrderBy(e => e)) + "]";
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

    public static void Merge<TElement>(this IStorage<TElement>? list)
        where TElement : class, IHasId, IHasCount {
        if (list == null) {
            return;
        }

        var elements = list.ToArray();
        var elementIds = elements.Select(e => e.Id).Distinct().ToHashSet();
        list.Clear();

        foreach (var elementId in elementIds) {
            var element = elements.First(e => e.Id == elementId);
            element.Count = elements.Where(e => e.Id == elementId).Sum(e => e.Count);
            list.Add(element);
        }
    }
}