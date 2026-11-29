using LP.Utils;

namespace LP;

public static class StorageExtensions {
    extension<TItem>(IStorage<TItem> storage)
    {
        public int CountElements() {
            return storage.CountElements(_ => true);
        }

        public void Clear() {
            storage.RemoveRange(storage.ToArray());
        }
    }

    extension<TElement>(IEnumerable<TElement>? elements)
    {
        public string Stringify(string separator = ",") {
            return elements.Stringify(TryStringify, separator);
        }

        public string Stringify(Func<TElement, string> stringify, string separator = ",") {
            if (elements == null) {
                return "null";
            }

            return "[" + string.Join(separator, elements.Select(stringify).OrderBy(e => e)) + "]";
        }
    }

    public static string TryStringify<TElement>(this TElement? element) {
        return (element as IHasStringify)?.Stringify() ?? element?.ToString() ?? element?.GetType().Name ?? "???";
    }

    extension<TElement>(IStorage<TElement> storage)
    {
        public void AddRange(IEnumerable<TElement> elements) {
            foreach (var element in elements) {
                storage.Add(element);
            }
        }

        public void AddRange(params TElement[] elements) {
            foreach (var element in elements) {
                storage.Add(element);
            }
        }
    }

    public static void RemoveById<TElement>(this IStorage<TElement> storage, string id, int count = 1) where TElement : class, IHasId, IHasCount {
        var toRemove = count;
        foreach (var element in storage) {
            if (toRemove <= 0) {
                break;
            }

            if (element.Id != id) {
                continue;
            }

            var substract = Math.Min(toRemove, element.Count);
            element.Count -= substract;
            toRemove -= substract;
        }

        storage.Merge();

        if (toRemove > 0) {
            Loggers.Instance.Error($"Could not find enough {id} to remove ({count} requested, {count - toRemove} found)");
        }
    }

    extension<TElement>(IStorage<TElement> storage)
    {
        public void RemoveRange(IEnumerable<TElement> elements) {
            foreach (var element in elements) {
                storage.Remove(element);
            }
        }

        public void RemoveRange(params TElement[] elements) {
            foreach (var element in elements) {
                storage.Remove(element);
            }
        }
    }

    public static void Merge<TElement>(this IStorage<TElement>? list)
        where TElement : class, IHasId, IHasCount {
        if (list == null) {
            return;
        }

        var elements = list.ToArray();
        list.Clear();
        list.AddRange(elements);
    }

    public static int CountElements(this IStorage<IResource> storage, string resourceId) {
        return storage.CountElements(r => r.Id == resourceId);
    }
}