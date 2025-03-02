using LP.Resources;

namespace LP;

public interface IHasInventory {
    Storage<IResource> Inventory { get; }
}