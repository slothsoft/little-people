namespace LP;

public record Peop(string? Id = null, string TypeId = PeopIds.IdBirb) : IPeop
{
    public string Id { get; } = Id ?? Guid.NewGuid().ToString();
    public string TypeId { get; } = TypeId;
    public int Count { get; set; } = 1;
    public IStorage<IResource> Inventory { get; set; } = new Storage<IResource>();
    public long? TimeLeftToSimulate { get; set; }
    public long? CurrentProgress { get; set; }
    public bool AllowPeopsMerge { get; set; } = true;
    private IHasProperties _properties = new HasProperties();

    string IHasStringify.Stringify() {
        var inventoryString = Inventory.Any() ? Inventory.Stringify() : "[]";
        return $"Peop(id={Id} (type={TypeId}), timeLeft={TimeLeftToSimulate}, inventory={inventoryString})";
    }

    bool IHasId<string>.IsSameAs(IHasId<string> other) {
        if (GetType() != other.GetType()) return false;

        if (AllowPeopsMerge)
        {
            if (Id == (other as IHasIdAndCount)?.Id) return true;
            if (TimeLeftToSimulate != ((IPeop) other).TimeLeftToSimulate) return false;
            if (CurrentProgress != ((IPeop) other).CurrentProgress) return false;
            if (TypeId != ((IPeop) other).TypeId) return false;
            return Inventory.Stringify() == ((IPeop) other).Inventory.Stringify();
        }

        return Id == (other as IHasIdAndCount)?.Id;
    }

    public string? GetProperty(string key)
    {
        return _properties.GetProperty(key);
    }

    public void SetProperty(string key, string? value)
    {
        _properties.SetProperty(key, value);
    }
}