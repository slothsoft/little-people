using LP.Ui.DevConsole;

namespace LP.Ui.Tests.DevConsole;

public class TestCommand(string id) : IConsoleCommand
{
    public string Id { get; } = id;
    public string Name { get; } = id;
    public string Description => "this is a description";

    public bool Executed { get; private set; }
    public IReadOnlyList<string> Arguments { get; private set; } = Array.Empty<string>();

    public ConsoleResult Result { get; set; } = new(new ConsoleLine("Executed", ConsoleStyle.Normal));

    public ConsoleResult Execute(IReadOnlyList<string> arguments)
    {
        Executed = true;
        Arguments = arguments;
        return Result;
    }

    public bool IsSameAs(IHasId<string> other)
    {
        if (GetType() != other.GetType()) return false;
        return Id == other.Id;
    }
}