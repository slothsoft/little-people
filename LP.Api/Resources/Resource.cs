namespace LP;

public record Resource : IResource, IHasStringify {
    public Resource(string id, int count = 1) {
        Id = id;
        Count = count;
    }
    public string Id { get; set; }
    public int Count { get; set; }

    public string Stringify() {
        return $"{Id}:{Count}";
    }

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}