using LP.Resources;

namespace LP.Constructions.Tests;

public class TestHasInventory(Storage<IResource>? inventory) : IHasInventory {
    public Storage<IResource> Inventory { get; } = inventory ?? [];
}