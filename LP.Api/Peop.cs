namespace LP;

public class Peop : IPeop {
    public string Id => Inventory.Stringify() + (TimeLeftToSimulate == null ? "" : (":" + TimeLeftToSimulate));
    public int Count { get; set; } = 1;
    public IStorage<IResource> Inventory { get; init; } = new Storage<IResource>();
    public long? TimeLeftToSimulate { get; set; }
}