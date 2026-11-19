namespace LP.GodotGame.GameVisuals;

public class GodotGameContext : GameContext
{
    public GodotGameContext(
        MouseModeController mouseModeController, 
        AudioController audioController,
        params IGameComponent[] gameExtensions) : base(gameExtensions)
    {
        Logger = new GodotLogger();
        
        _services.Register(new ServiceDescriptor(typeof(MouseModeController).FullName!, () => mouseModeController));
        _services.Register(new ServiceDescriptor(typeof(AudioController).FullName!, () => audioController));
    }
}
