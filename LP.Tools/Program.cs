 
using LP.Tools.Commands;
using LP.Ui.DevConsole;

var commandManager = new CommandManager();
commandManager.Register(new HelpCommand(commandManager));
commandManager.Register(new CleanCommand());
commandManager.Register(new MergeCommand());
commandManager.Register(new FlatColorCommand());
commandManager.Register(new PaletteCommand());

var commandParser = new CommandParser(commandManager);
var result = commandParser.Parse(args);

foreach (var consoleLine in result.Lines)
{
    Console.WriteLine(consoleLine.Text);
}