namespace LP.Constructions;

public class Warehouse : AbstractConstruction {
    public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        context.Player.Inventory.AddRange(Inventory);
        Inventory.Clear();
        return Task.CompletedTask;
    }
}