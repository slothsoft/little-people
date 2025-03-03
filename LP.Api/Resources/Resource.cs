namespace LP;

public record Resource(string Id, int Count = 1) : IResource, IHasStringify {
    public int Count { get; set; } = Count;

    public string Stringify() {
        return $"{Id}:{Count}";
    }
}