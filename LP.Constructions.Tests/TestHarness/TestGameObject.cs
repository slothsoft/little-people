namespace LP.Constructions.Tests;

public class TestGameObject(IStorage<IPeop>? people = null, IStorage<IResource>? inventory = null) : IGameObject {
    public IStorage<IResource> Inventory { get; } = inventory ?? new Storage<IResource>();
    public IStorage<IPeop> People { get; } = people ?? new Storage<IPeop>();

    public Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        return Task.CompletedTask; // nothing to do
    }
}