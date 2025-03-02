using LP.Resources;

namespace LP;

public class Peop : IGameObject, IHasCount, IHasInventory {
    public int Count { get; set; } = 1;
    public Storage<IResource> Inventory { get; init; } = [];
    
    public bool IsSame(IHasCount other) {
        return false;
    }
    
    public Task UpdateAsync(long timePassedInMs) {
        throw new NotImplementedException();
    }
}