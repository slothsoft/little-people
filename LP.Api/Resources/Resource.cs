namespace LP.Resources;

public record Resource(string Id, int Count = 1) : IResource {
    
    public int Count { get; set; } = Count;
}