namespace LP;

public record Resource : IResource, IHasStringify {
    public Resource(string id, int count = 1) {
        Id = id;
        Count = count;
    }
    public string Id { get; set; }
    public int Count { get; set; }
    public long? TimeLeftToSimulate { get; set; }
    public long? CurrentProgress { get; set; }

    public string Stringify() {
        return $"{Id}:{Count}, timeLeft={TimeLeftToSimulate}";
    }

    public bool IsSameAs(IHasId<string> other) {
        if (GetType() != other.GetType()) return false;
        if (Id != (other as IHasIdAndCount)?.Id) return false;
        if (TimeLeftToSimulate != ((IResource) other).TimeLeftToSimulate) return false;
        return CurrentProgress == ((IResource) other).CurrentProgress;
    }
}