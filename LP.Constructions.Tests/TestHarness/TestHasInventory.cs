namespace LP.Constructions.Tests;

public class TestHasInventory(Storage<IResource>? inventory = null) : IHasInventory {
    public IStorage<IResource> Inventory { get; } = inventory ?? [];
}