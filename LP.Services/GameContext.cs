using System.Reflection;

namespace LP.Services;

public class GameContext : IGameContext {
    private readonly ConstructionManager _constructions = new();
    private readonly ServiceManager _services = new();

    public GameContext(Assembly? startAssembly = null) : this(
        AppDomain.CurrentDomain
            .GetReferencedAssemblies(startAssembly: startAssembly, namePredicate: name => name.FullName.StartsWith("LP"))
            .SelectMany(a => a.GetTypes())
            .Where(t => typeof(IGameExtension).IsAssignableFrom(t) && t is {IsInterface: false, IsAbstract: false})
            .Select(t => (IGameExtension) Activator.CreateInstance(t)!)
            .ToArray()) {
    }

    internal GameContext(params IGameExtension[] gameExtensions) {
        foreach (var gameExtension in gameExtensions) {
            gameExtension.RegisterConstructions(_constructions);
            gameExtension.RegisterServices(_services);
        }
    }

    public IConstructionProvider Constructions => _constructions;
    public IServiceProvider Services => _services;
}