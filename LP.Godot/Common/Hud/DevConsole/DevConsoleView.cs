using Godot;
using System;
using LP.GodotGame.Common.Hud.DevConsole;
using LP.Ui.DevConsole;

public partial class DevConsoleView : PanelContainer
{
	private CommandParser _parser;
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

	private static string Format(ConsoleLine line)
	{
		return line.Style switch
		{
			ConsoleStyle.Warning => $"[color=blue]{line.Text}[/color]",
			ConsoleStyle.Error => $"[color=brown]{line.Text}[/color]",
			ConsoleStyle.Exception => $"[b][color=red]{line.Text}[/color][b]",
			_ => line.Text.StartsWith('>') ? $"[color=Darkslategray]{line.Text}[/color]" : line.Text,
		};
	}
}
