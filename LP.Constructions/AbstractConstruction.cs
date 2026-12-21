namespace LP.Constructions;

public abstract class AbstractConstruction : IConstruction {
    
    private readonly IHasProperties _properties = new HasProperties();
    
    public string Id
    {
        get => field ??= Guid.NewGuid().ToString();
        set;
    }

    public int NeedsPeople { get; protected set; } = 1;
    public bool ProducesPeople { get; protected set; } = false;

    public string[] ConsumesInventory { get; protected set; } = [];
    public string[] ProducesInventory { get; protected set; } = [];
    
    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }

    public IStorage<IPeop> People { get; set; } = new Storage<IPeop>();
    public IStorage<IResource> Inventory { get; set; } = new Storage<IResource>();

    public abstract Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs);
    
    public string? GetProperty(string key)
    {
        return _properties.GetProperty(key);
    }

    public void SetProperty(string key, string? value)
    {
        _properties.SetProperty(key, value);
    }
}