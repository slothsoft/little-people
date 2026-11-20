using Godot;

namespace LP.GodotGame.GameVisuals;

public interface IMouseMode
{
    public static readonly IMouseMode Empty = new EmptyMouseMode();
    
    void Activate();
    void Deactivate();
    void HandleInput(InputEvent @event);
}

internal class EmptyMouseMode : IMouseMode
{
    public void Activate()
    {
        // no-op
    }

    public void Deactivate()
    {
        // no-op
    }

    public void HandleInput(InputEvent @event)
    {
        // no-op
    }
}