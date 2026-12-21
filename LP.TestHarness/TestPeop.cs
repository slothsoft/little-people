namespace LP.TestHarness;

/// <summary>
/// Test peop have no needs, so we can better calculate what is happening to their constructions.
/// </summary>
/// <param name="Id"></param>
/// <param name="TypeId"></param>
public record TestPeop(string? Id = null, string TypeId = PeopIds.IdBirb) : IPeop
{
    internal const string StateWorking = "working";
    
    public string Id { get; } = Id ?? Guid.NewGuid().ToString();
    public string TypeId { get; } = TypeId;
    public int Count { get; set; } = 1;
    public IStorage<IResource> Inventory { get; set; } = new Storage<IResource>();
    public long? TimeLeftToSimulate { get; set; }
    public long? CurrentProgress { get; set; }
    private readonly IHasProperties _properties = new HasProperties();

    string IHasStringify.Stringify() {
        var inventoryString = Inventory.Any() ? Inventory.Stringify() : "[]";
        return $"TestPeop(id={Id} (type={TypeId}), timeLeft={TimeLeftToSimulate}, inventory={inventoryString})";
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
        return Task.CompletedTask;
    }
}