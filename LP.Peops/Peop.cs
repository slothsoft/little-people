namespace LP.Peops;

/// <summary>
/// A general class for the basic peop types.
/// </summary>
/// <param name="Id"></param>
/// <param name="TypeId"></param>
public record Peop(string? Id = null, string TypeId = PeopIds.IdBirb) : IPeop, ICanEat, ICanSleep, ICanBreathe
{
    public string Id { get; } = Id ?? Guid.NewGuid().ToString();
    public string TypeId { get; } = TypeId;
    public int Count { get; set; } = 1;
    public IStorage<IResource> Inventory { get; set; } = new Storage<IResource>();
    public long? TimeLeftToSimulate { get; set; }
    public long? CurrentProgress { get; set; }
    private readonly IHasProperties _properties = new HasProperties();

    public string CurrentState { get; set; } = PeopSimulator.StateWorking;
    public float Hunger { get; set; }
    public float Fatigue { get; set; }
    public float Suffocation { get; set; }

    string IHasStringify.Stringify() {
        var inventoryString = Inventory.Any() ? Inventory.Stringify() : "[]";
        return $"Peop(id={Id} (type={TypeId}), timeLeft={TimeLeftToSimulate}, inventory={inventoryString})";
    }

    bool IHasId<string>.IsSameAs(IHasId<string> other) {
        if (GetType() != other.GetType()) return false;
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

    public Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs)
    {
        var simulator = context.GetPeopDescriptor(TypeId).CreateSimulator();
        simulator.Update(context, this, timePassedInMs);
        return Task.CompletedTask;
    }
}