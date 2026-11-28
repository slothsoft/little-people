using Godot;
using LP.Ui.DevConsole;

namespace LP.GodotGame.Common.Hud.DevConsole;

public class CollisionHintsCommand(Node parent) : IConsoleCommand
{
    public string Id => "collisionhints";
    public string Name => "Toggle the collision hints on or off";
    public string Description => "Toggle the collision hints on or off";

    public ConsoleResult Execute(IReadOnlyList<string> arguments)
    {
        var toggle = !parent.GetTree().DebugCollisionsHint;
        parent.GetTree().DebugCollisionsHint = toggle;
        return new ConsoleResult(new ConsoleLine($"Toggled collision hints to {toggle}"));
    }
    
    public bool IsSameAs(IHasId<string> other) {
        if (GetType() != other.GetType()) return false;
        return Id == other.Id;
    }
}