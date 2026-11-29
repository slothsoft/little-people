namespace LP.Ui.DevConsole;

public interface IConsoleCommand : IHasId
{
    string Name { get; }
    string Description { get; }
    ConsoleResult Execute(IReadOnlyList<string> arguments);
}