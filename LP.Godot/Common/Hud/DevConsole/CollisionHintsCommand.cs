using Godot;
using LP.Ui.DevConsole;

namespace LP.GodotGame.Common.Hud.DevConsole;

public class CollisionHintsCommand(Node parent) : IConsoleCommand
{
    public string Id => "collisionhints";
    public string Name => "Shows collision hints";
    public string Description => "Without arguments, toggles the collision hints (of newly created physical bodies). Can use one bool argument.";

    public ConsoleResult Execute(IReadOnlyList<string> arguments)
    {
        var result = new List<ConsoleLine>();

        bool? parsed = null;
        if (arguments.Count > 0 && !ConsoleParameters.ParseBool(arguments[0], out parsed))
        {
            result.Add(new ConsoleLine($"Could not parse value {arguments[0]}!", ConsoleStyle.Warning));
        }
        if (parsed is not null)
        {
            parent.GetTree().DebugCollisionsHint = parsed.Value;
            result.Add(new ConsoleLine($"Set collision hints visibility to {parsed}!"));
            return new ConsoleResult(result.ToArray());
        }
        var toggle = !parent.GetTree().DebugCollisionsHint;
        parent.GetTree().DebugCollisionsHint = toggle;
        return new ConsoleResult(new ConsoleLine($"Toggle collision hints visibility to {toggle}"));
    }
    
    public bool IsSameAs(IHasId<string> other) {
        if (GetType() != other.GetType()) return false;
        return Id == other.Id;
    }
}