namespace LP;

public class Peop : IPeop, IHasStringify {
    public string Id => Inventory.Stringify();
    public int Count { get; set; } = 1;
    public IStorage<IResource> Inventory { get; init; } = new Storage<IResource>();

    public string Stringify() {
        return $"Peop{Inventory.Stringify()}";
    }
}