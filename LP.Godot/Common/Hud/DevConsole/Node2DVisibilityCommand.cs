using Godot;
using LP.Ui.DevConsole;

namespace LP.GodotGame.Common.Hud.DevConsole;

public class Node2DVisibilityCommand(string id, string nodeDisplayName, Node2D node) : IConsoleCommand
{
    public string Id { get; } = id;
    public string Name { get; } = $"Changes visibility of {nodeDisplayName}";
    public string Description { get; } = $"Without arguments, toggles the visibility of {nodeDisplayName}. Can use one bool argument.";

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
            node.Visible = parsed.Value;
            result.Add(new ConsoleLine($"Set {nodeDisplayName} visibility to {parsed}!"));
            return new ConsoleResult(result.ToArray());
        }
        var toggle = !node.Visible;
        node.Visible = toggle;
        return new ConsoleResult(new ConsoleLine($"Toggle {nodeDisplayName} visibility to {toggle}"));
    }
    
    public bool IsSameAs(IHasId<string> other) {
        if (GetType() != other.GetType()) return false;
        return Id == other.Id;
    }
}