namespace LP.Constructions;

public class Warehouse : AbstractConstruction {

    public Warehouse()
    {
        NeedsPeople = 0;
        ConsumesInventory = ResourceIds.All.ToArray();
    }
    
    public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        var inventory = Inventory.ToArray();
        if (inventory.Length > 0)
        {
            foreach (var resource in inventory)
            {
                // normalize resources for the main inventory
                resource.CurrentProgress = null;
                resource.TimeLeftToSimulate = null;
            }
            context.Player.Inventory.AddRange(inventory);
            Inventory.Clear();
        }
        return Task.CompletedTask;
    }
}