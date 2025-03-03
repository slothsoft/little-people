using LP.Resources;

namespace LP.Constructions.Tests;

public class TestHasInventory(Storage<IResource>? inventory = null) : IHasInventory {
    public Storage<IResource> Inventory { get; } = inventory ?? [];
}