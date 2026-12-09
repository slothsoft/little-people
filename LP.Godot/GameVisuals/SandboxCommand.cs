using LP.Ui.DevConsole;

namespace LP.GodotGame.GameVisuals;

public class SandboxCommand(IGame game) : IConsoleCommand
{
    public string Id { get; } = "sandbox";
    public string Name { get; init; } = "Sandbox Mode";
    public string Description { get; init; } = "Allows building without resource costs";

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
            game.Player.Settings.Sandbox = parsed.Value;
            result.Add(new ConsoleLine($"Set {Name} to {parsed}!"));
            return new ConsoleResult(result.ToArray());
        }
        var toggle = !game.Player.Settings.Sandbox;
        game.Player.Settings.Sandbox = toggle;
        return new ConsoleResult(new ConsoleLine($"Toggle {Name} to {toggle}"));
    }
    
    public bool IsSameAs(IHasId<string> other) {
        if (GetType() != other.GetType()) return false;
        return Id == other.Id;
    }
}