namespace LP.TestHarness;

public record TestUpdateContext(IEnumerable<IConstruction> GameObjects, IPlayer Player) : IUpdateContext {
    public IEnumerable<IConstruction> GameObjects { get; } = GameObjects;

    public IPlayer Player { get; } = Player;
    
    public PeopDescriptor GetPeopDescriptor(string id)
    {
        return new PeopDescriptor(PeopIds.IdBirb, timeLeftToSimulate => new TestPeop(Guid.NewGuid().ToString())
        {
            TimeLeftToSimulate = timeLeftToSimulate,
        });
    }
}