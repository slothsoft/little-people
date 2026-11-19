using Godot;
using LP.GameModes;

namespace LP.GodotGame.BoardVisuals;

public partial class GameView : Node2D
{
	private BoardView _boardView;
	private LP.GodotGame.ConstructionVisuals.BuildMenuView _buildMenuView;
	private IGame _game;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_boardView = GetNode<BoardView>("BoardView");
		_buildMenuView = GetNode<LP.GodotGame.ConstructionVisuals.BuildMenuView>("BuildMenuView");
	}
	
	public void Initialize(IGame game)
	{
		_game = game;
		_boardView.Initialize(game.GameContext, game.BaseBoard);
		_buildMenuView.Initialize(game.GameContext);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
