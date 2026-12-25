using LP.Utils;

namespace LP.TestHarness;

public record TestUpdateContext(IEnumerable<IConstruction> GameObjects, IPlayer Player) : IUpdateContext {

    public TestUpdateContext() : this(new List<IConstruction>(), new Player())
    {
        
    }

    public ILogger Logger { get; } = new ConsoleLogger();
    public IEnumerable<IConstruction> GameObjects { get; } = GameObjects;
    public IPlayer Player { get; } = Player;
    
    public virtual PeopDescriptor GetPeopDescriptor(string id)
    {
        return new PeopDescriptor(id, timeLeftToSimulate => new TestPeop(Guid.NewGuid().ToString())
        {
            TimeLeftToSimulate = timeLeftToSimulate,
        })
        {
            Hunger = NeedDescriptor.NoNeed("feeding"),
            Fatigue = NeedDescriptor.NoNeed("resting"), 
            Suffocation = NeedDescriptor.NoNeed("gasping"), 
        };
    }
}