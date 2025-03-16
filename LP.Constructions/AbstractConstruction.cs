namespace LP.Constructions;

public abstract class AbstractConstruction : IConstruction {
    private string? _id;

    // TODO: [JsonIgnore]
    public string Id {
        get => _id ??= Guid.NewGuid().ToString();
        set => _id = value;
    }

    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }

    public IStorage<IPeop> People { get; set; } = new Storage<IPeop>();
    public IStorage<IResource> Inventory { get; set; } = new Storage<IResource>();

    public abstract Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs);
}