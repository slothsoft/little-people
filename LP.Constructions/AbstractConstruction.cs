using LP.Resources;

namespace LP.Constructions;

public abstract class AbstractConstruction : IGameObject, IHasPeople, IHasInventory {

    public Storage<IPeop> People { get; } = new();
    public Storage<IResource> Inventory { get; } = new();
    
    public abstract Task UpdateAsync(long timePassedInMs);
}