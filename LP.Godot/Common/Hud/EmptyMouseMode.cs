using Godot;

namespace LP.GodotGame.Common.Hud;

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