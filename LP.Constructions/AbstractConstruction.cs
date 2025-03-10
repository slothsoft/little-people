namespace LP.Constructions;

public abstract class AbstractConstruction : IConstruction {
    public IStorage<IPeop> People { get; } = new Storage<IPeop>();
    public IStorage<IResource> Inventory { get; } = new Storage<IResource>();

    public abstract Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs);
}