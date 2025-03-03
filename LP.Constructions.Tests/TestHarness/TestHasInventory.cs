namespace LP.Constructions.Tests;

public class TestHasInventory(IStorage<IResource>? inventory = null) : IHasInventory {
    public IStorage<IResource> Inventory { get; } = inventory ?? new Storage<IResource>();
}