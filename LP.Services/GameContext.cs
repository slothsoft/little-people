using System.Reflection;
using LP.Services;
using LP.Utils;

namespace LP;

public class GameContext : IGameContext {
   
    protected readonly ConstructionManager _constructions = new();
    protected readonly ServiceManager _services = new();

    public GameContext(Assembly? startAssembly = null) : this(AppDomain.CurrentDomain.FetchGameComponents(startAssembly)) {
    }

    public GameContext(params IGameComponent[] gameExtensions) {
        foreach (var gameExtension in gameExtensions) {
            gameExtension.RegisterConstructions(_constructions);
            gameExtension.RegisterServices(_services);
        }
    }

    public ILogger Logger { get; set; } = new ConsoleLogger();
    public IConstructionProvider Constructions => _constructions;
    public IServiceProvider Services => _services;
}