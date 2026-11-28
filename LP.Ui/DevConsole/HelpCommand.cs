namespace LP.Ui.DevConsole;

public class HelpCommand(IProvider<string, IConsoleCommand> commandProvider) : IConsoleCommand
{
    public string Id => "help";
    public string Name => "Shows the help";
    public string Description => "Shows this help\noptionally add the command behind help (e.g. 'help godmode') to get more information for it";

    public ConsoleResult Execute(IReadOnlyList<string> arguments)
    {
        var lines = new List<ConsoleLine>();
        if (arguments.Count > 0)
        {
            var otherCommand = commandProvider.Find(arguments[0]);
            if (otherCommand is not null)
            {
                lines.Add(new(otherCommand.Description));
                return new ConsoleResult(lines.ToArray());
            }
            lines.Add(new($"Command {arguments[0]} was not found!", ConsoleStyle.Error));
        }
        
        const int firstColumnSize = 20;
        lines.AddRange(commandProvider.FindAll()
            // order the commands
            .OrderBy(c => c.Id)
            // create a simple table from the commands
            .Select(c => c.Id + string.Join(string.Empty, Enumerable.Repeat(' ', firstColumnSize - c.Id.Length)) + ' ' + c.Name)
            // now make console lines
            .Select(s => new ConsoleLine(s)));
        
        return new ConsoleResult(lines.ToArray());
    }
    
    public bool IsSameAs(IHasId<string> other) {
        if (GetType() != other.GetType()) return false;
        return Id == other.Id;
    }
}