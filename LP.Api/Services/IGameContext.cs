using LP.Utils;

namespace LP;

/// <summary>
/// This interfaces is for hooking everything together. Will find all classes with of interface IGameExtension. Then you can get access to:
/// <ul>
/// <li>all IConstructions</li>
/// <li>all available services</li>
/// </ul>
/// </summary>
public interface IGameContext {
    
    public ILogger Logger { get; }

    public IConstructionProvider Constructions { get; }

    public IServiceProvider Services { get; }
}