namespace LP;

public class Peop : IPeop
{
    public string Id { get; internal init; } = Guid.NewGuid().ToString();
    public int Count { get; set; } = 1;
    public IStorage<IResource> Inventory { get; init; } = new Storage<IResource>();
    public long? TimeLeftToSimulate { get; set; }
    public long? CurrentProgress { get; set; }
}