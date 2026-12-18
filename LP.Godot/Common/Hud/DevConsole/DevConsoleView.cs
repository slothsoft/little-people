using Godot;
using LP.Ui.DevConsole;

namespace LP.GodotGame.Common.Hud.DevConsole;

[Tool]
public partial class DevConsoleView : PanelContainer
{
	[Export]
	public string ColorNormal { get; set; } = "Darkslategray";
	[Export]
	public string ColorWarning { get; set; } = "blue";
	[Export]
	public string ColorError { get; set; } = "brown";
	[Export]
	public string ColorException { get; set; } = "red";
	
	private readonly CommandParser _parser;
	private RichTextLabel _output = null!;
	private LineEdit _input = null!;

	public CommandManager CommandManager { get; set; }

	public DevConsoleView()
	{
		CommandManager = new CommandManager();
		CommandManager.Register(new HelpCommand(CommandManager));
		CommandManager.Register(new CollisionHintsCommand(this));
		CommandManager.Register(new ConsoleCommand("additem", _ => new())
		{
			Name = "Add Item",
			Description = "Adds an item with the specific count (or 1, if no count is given)",
		});

		_parser = new CommandParser(CommandManager);
	}

	public override void _Ready()
	{
		_output = GetNode<RichTextLabel>("VBoxContainer/Output");
		_input = GetNode<LineEdit>("VBoxContainer/Input");

		_input.TextSubmitted += OnTextSubmitted;

		if (Engine.IsEditorHint())
		{
			OnTextSubmitted("help");
		}
	}

	private void OnTextSubmitted(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
			return;

		var result = _parser.Parse(text);
		_output.AppendText(string.Join('\n', result.Lines.Select(Format)) + '\n');
		_output.ScrollToLine(_output.GetLineCount() - 1);
		_input.Clear();
	}

	private string Format(ConsoleLine line)
	{
		return line.Style switch
		{
			ConsoleStyle.Warning => $"[color={ColorWarning}]{line.Text}[/color]",
			ConsoleStyle.Error => $"[color={ColorError}]{line.Text}[/color]",
			ConsoleStyle.Exception => $"[b][color={ColorException}]{line.Text}[/color][b]",
			_ => line.Text.StartsWith('>') ? $"[color={ColorNormal}]{line.Text}[/color]" : line.Text,
		};
	}
}
