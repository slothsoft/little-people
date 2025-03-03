using LP.Resources;

namespace LP.Constructions;

public class ResourceSlide(IHasInventory Origin, IHasInventory Target, int Length) : AbstractConstruction {
    public const long TimeToExecutePerLengthInMs = 1000;

    private readonly IDictionary<IResource, long> _progress = new Dictionary<IResource, long>();
    
    public override Task UpdateAsync(long timePassedInMs) {
        var allResources = Origin.Inventory.Concat(Inventory).ToArray();
        foreach (var resource in allResources) {
            var progress = _progress.TryGetValue(resource, out var value) ? value : 0;
            progress += timePassedInMs;
            
            Origin.Inventory.Remove(resource);
            Inventory.Remove(resource);
            if (progress >= Length * TimeToExecutePerLengthInMs) {
                Target.Inventory.Add(resource);
                _progress.Remove(resource);
            } else {
                Inventory.Add(resource);
                _progress[resource] = progress;
            }
        }

        return Task.CompletedTask;
    }
}