using Godot;

namespace LP.GodotGame.Common.Controllers;

public interface IMouseMode
{
    public static readonly IMouseMode Empty = new EmptyMouseMode();
    
    void Activate();
    void Deactivate();
    void HandleInput(InputEvent @event);
}