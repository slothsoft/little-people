namespace LP;

public interface IPeop : IHasIdAndCount, IHasInventory, IHasStringify {
    public long? TimeLeftToSimulate { get; set; }
    public long? CurrentProgress { get; set; }

    string IHasStringify.Stringify() {
        var inventoryString = Inventory.Any() ? Inventory.Stringify() : "[]";
        return $"Peop(id={Id}, timeLeft={TimeLeftToSimulate}, inventory={inventoryString})";
    }

    bool IHasId<string>.IsSameAs(IHasId<string> other) {
        if (GetType() != other.GetType()) return false;
        if (Id == (other as IHasIdAndCount)?.Id) return true;
        if (TimeLeftToSimulate != ((IPeop) other).TimeLeftToSimulate) return false;
        if (CurrentProgress != ((IPeop) other).CurrentProgress) return false;
        return Inventory.Stringify() == ((IPeop) other).Inventory.Stringify();
    }
}