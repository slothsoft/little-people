using LP.Utils;

namespace LP;

public interface IUpdateContext {
    public ILogger Logger { get; }
    
    IPlayer Player { get; }
    IEnumerable<IConstruction> GameObjects { get; }

    PeopDescriptor GetPeopDescriptor(string id);
}