namespace LP.Ui.DevConsole;

public class CommandParser(IProvider<string, IConsoleCommand> commandProvider)
{
    public ConsoleResult Parse(string input)
    {
        var commandAndArguments = input.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        if (commandAndArguments.Length == 0)
        {
            return new ConsoleResult();
        }
        return Parse(commandAndArguments);
    }

    public ConsoleResult Parse(params string[] commandAndArguments)
    {
        var command = commandProvider.Find(commandAndArguments[0].ToLower());
        var lines = new List<ConsoleLine>
        {
            new("> " + string.Join(" ", commandAndArguments)),
        };
        
        if (command == null)
        {
            lines.Add(new($"Command {commandAndArguments[0]} was not found!", ConsoleStyle.Error));
            return new ConsoleResult(lines.ToArray());
        }
        
        return new ConsoleResult(lines.ToArray()) + command.Execute(commandAndArguments.Skip(1).ToArray());
    }
}