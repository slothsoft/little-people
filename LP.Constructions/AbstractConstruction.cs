namespace LP.Constructions;

public abstract class AbstractConstruction : IConstruction {
    
    public string Id
    {
        get => field ??= Guid.NewGuid().ToString();
        set;
    }

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }

    public IStorage<IPeop> People { get; set; } = new Storage<IPeop>();
    public IStorage<IResource> Inventory { get; set; } = new Storage<IResource>();

    public abstract Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs);
}