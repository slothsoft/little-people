namespace LP.GodotGame.GameVisuals;

public class GodotGameContext : GameContext
{
    public GodotGameContext(params IGameComponent[] gameExtensions) : base(gameExtensions)
    {
        Logger = new GodotLogger();

        foreach (var constructionDescriptor in _constructions.FindAll())
        {
            constructionDescriptor.ResourceCosts = new NoResourceCost();
        }
    }

    public void RegisterSingleton<TType>(TType singleton)
    {
        _services.Register(ServiceDescriptor.ForSingleton(singleton));
    }
}
