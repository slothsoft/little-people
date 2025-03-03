namespace LP;

public static class IResourceUtils {
    public static IStorage<TItem> InStorage<TItem>(this TItem element)
        where TItem : class, IHasCount {
        return new Storage<TItem> {element};
    }
}