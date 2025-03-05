namespace LP;

public class Peop : IPeop {

    // TODO: all changes to these fields should be done via storage so it can be merged
    public string Id => Inventory.Stringify();
    public int Count { get; set; } = 1;
    public IStorage<IResource> Inventory { get; init; } = new Storage<IResource>();
    public long? TimeLeftToSimulate { get; set; }

    public Task UpdateAsync(long timePassedInMs) {
        throw new NotImplementedException();
    }
}