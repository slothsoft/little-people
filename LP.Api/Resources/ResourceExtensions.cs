namespace LP;

public static class ResourceExtensions {
    public static IStorage<TItem> InStorage<TItem>(this TItem element)
        where TItem : class, IHasId, IHasCount {
        return new Storage<TItem> {element};
    }
}