using Godot;
using LP;
using LP.GodotGame;
using LP.GodotGame.Common.Hud;
using LP.GodotGame.GameVisuals;
using LP.GodotGame.Utils;
using LP.Utils;

public partial class DemolishConstruction : Button
{
	private NodePicker _nodePicker = null!;
	
	private IGame? _game;
	private ILogger _logger = new GodotLogger().OfType<DemolishConstruction>();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_nodePicker = GetNode<NodePicker>("NodePicker");
		Pressed += OnPressed;
	}

	public void Initialize(IGame game)
	{
		_game = game;
		_logger = game.GameContext.Logger;
	}
	
	private void OnPressed()
	{
		if (_game == null)
		{
			_logger.SafeError("[] Initialize() was not called");
			return;
		}
		_game.GameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxClick);
		var mouseMode = new DemolishConstructionMouseMode(_game, _nodePicker);
		_game.GameContext.GetService<MouseModeController>().SwitchMode(mouseMode);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
