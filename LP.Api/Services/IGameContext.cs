using LP.Utils;

namespace LP;

/// <summary>
/// This interfaces is for hooking everything together. Will find all classes of the interface IGameExtension. Then you can get access to:
/// <ul>
/// <li>all IConstructions</li>
/// <li>all available services</li>
/// </ul>
/// </summary>
public interface IGameContext {
    
    // TODO: think about this interface - we cannot use IGame here, but this seems like at least one layer too much
    
    public ILogger Logger { get; }

    public IConstructionProvider Constructions { get; }

    public IServiceProvider Services { get; }
}