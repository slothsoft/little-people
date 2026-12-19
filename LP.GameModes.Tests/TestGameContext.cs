using LP.Utils;

namespace LP.GameModes.Tests;

public class TestGameContext : IGameContext
{
    public ILogger Logger { get; } = new ConsoleLogger();
    public IConstructionProvider Constructions => null!;
    public IPeopManager Peops => null!;
    public IServiceProvider Services => null!;
}