using Godot;
using LP.GameModes;
using LP.GodotGame.BoardVisuals;

namespace LP.GodotGame.GameVisuals;

public partial class GameView : Node2D
{
	private BoardView _boardView;
	private ConstructionVisuals.BuildMenuView _buildMenuView;
	private IGame _game;

	public MouseModeController MouseModeController { get; private set; }
	public AudioController AudioController { get; private set; }
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_boardView = GetNode<BoardView>("BoardView");
		_buildMenuView = GetNode<ConstructionVisuals.BuildMenuView>("BuildMenuView");
		MouseModeController = GetNode<MouseModeController>("MouseModeController");
		AudioController = GetNode<AudioController>("AudioController");
	}
	
	public void Initialize(IGame game)
	{
		_game = game;
		_boardView.Initialize(game.GameContext, game.BaseBoard);
		_buildMenuView.Initialize(game.GameContext);
		
		// TODO: the MouseModeController is already part of the GameContext, so... circlular dependencies ☠️ 
		MouseModeController.Initialize(game.GameContext); 
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
