namespace LP;

public interface IHasInventory {
    IStorage<IResource> Inventory { get; }
}