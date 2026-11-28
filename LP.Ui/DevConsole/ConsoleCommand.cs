namespace LP.Ui.DevConsole;

public class ConsoleCommand(string id, Func<IReadOnlyList<string>, ConsoleResult> execute) : IConsoleCommand
{
    public string Id { get; } = id;
    public string Name { get; init; } = id;
    public string Description { get; init; } = string.Empty;

    public ConsoleResult Execute(IReadOnlyList<string> arguments)
    {
        try
        {
            return execute(arguments);
        }
        catch (Exception e)
        {
            return new ConsoleResult(new ConsoleLine(e.Message, ConsoleStyle.Exception));
        }
    }
    
    public bool IsSameAs(IHasId<string> other) {
        if (GetType() != other.GetType()) return false;
        return Id == other.Id;
    }
}