using Godot;
using LP.Constructions;
using LP.GameModes;
using LP.GodotGame.BoardVisuals;

namespace LP.GodotGame.GameVisuals;

public partial class GameView : Node2D
{
	private BoardView _boardView;
	private ConstructionVisuals.BuildMenuView _buildMenuView;
	private IGame _game;

	private MouseModeController _mouseModeController;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_boardView = GetNode<BoardView>("BoardView");
		_buildMenuView = GetNode<ConstructionVisuals.BuildMenuView>("BuildMenuView");
		_mouseModeController = GetNode<MouseModeController>("MouseModeController");
	}

	public IGameContext CreateGameContext(params IGameComponent[] gameExtensions)
	{
		var result = new GodotGameContext(gameExtensions.Concat([new BaseConstructionsComponent(), new GodotComponent()]).ToArray());
		result.RegisterSingleton(_mouseModeController);
		result.RegisterSingleton(GetNode<AudioController>("AudioController"));
		return result;
	}
	
	public void Initialize(IGame game)
	{
		_game = game;
		_boardView.Initialize(game.GameContext, game.BaseBoard);
		_buildMenuView.Initialize(game.GameContext);
		_mouseModeController.Initialize(game.GameContext); 
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
