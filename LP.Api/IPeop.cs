namespace LP;

public interface IPeop : IHasIdAndCount, IHasInventory, IHasStringify {
    // TODO: when updating, the people should get the time distance and get that removed by each construction they pass

    public long? TimeLeftToSimulate { get; set; }

    string IHasStringify.Stringify() {
        var inventoryString = Inventory.Any() ? Inventory.Stringify() : "[]";
        return $"Peop:{TimeLeftToSimulate}ms{inventoryString}";
    }
}