namespace LP.Constructions;

public class Warehouse : AbstractConstruction {

    public Warehouse()
    {
        NeedsPeople = 0;
        ConsumesInventory = ResourceIds.All.ToArray();
    }
    
    public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        if (Inventory.Any())
        {
            context.Player.Inventory.AddRange(Inventory);
            Inventory.Clear();
        }
        return Task.CompletedTask;
    }
}