using System.Text.Json.Serialization;

namespace LP.Constructions;

public abstract class AbstractConstruction : IConstruction {
    private string? _id;

    [JsonIgnore]
    public string Id {
        get => _id ??= Guid.NewGuid().ToString();
        set => _id = value;
    }

    public IStorage<IPeop> People { get; set; } = new Storage<IPeop>();
    public IStorage<IResource> Inventory { get; set; } = new Storage<IResource>();

    public abstract Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs);
}