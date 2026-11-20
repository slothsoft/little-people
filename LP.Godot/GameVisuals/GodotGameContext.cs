namespace LP.GodotGame.GameVisuals;

public class GodotGameContext : GameContext
{
    public GodotGameContext(params IGameComponent[] gameExtensions) : base(gameExtensions)
    {
        Logger = new GodotLogger();
    }

    public void RegisterSingleton<TType>(TType singleton)
    {
        _services.Register(new ServiceDescriptor(singleton!.GetType().FullName!, () => singleton));
    }
}
