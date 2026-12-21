namespace LP.TestHarness;

public class TestConstruction(IStorage<IPeop>? people = null, IStorage<IResource>? inventory = null, Action<TestConstruction, IUpdateContext, long>? updateMethod = null)
    : IConstruction {

    private readonly IHasProperties _properties = new HasProperties();
    
    public TestConstruction() : this(null) {
        // for json serialization
    }

    public string Id { get; set; } = Guid.NewGuid().ToString();
    public bool ProducesPeople { get; set; }
    public int NeedsPeople { get; set;}
    public string[] ConsumesInventory { get; set; } = [];
    public string[] ProducesInventory { get; set;} = [];
    public IStorage<IResource> Inventory { get; set; } = inventory ?? new Storage<IResource>();
    public IStorage<IPeop> People { get; set; } = people ?? new Storage<IPeop>();

    public Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        updateMethod?.Invoke(this, context, timePassedInMs);
        return Task.CompletedTask; // nothing to do
    }

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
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