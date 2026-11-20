using LP.Utils;

namespace LP.GameModes.Tests;

public class TestGameContext : IGameContext
{
    public ILogger Logger { get; } = new ConsoleLogger();
    public IConstructionProvider Constructions { get; }
    public IServiceProvider Services { get; }
}