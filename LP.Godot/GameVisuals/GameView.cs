using Godot;
using LP.Constructions;
using LP.GameModes;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;
using LP.GodotGame.Common.Hud;
using LP.GodotGame.Utils;

namespace LP.GodotGame.GameVisuals;

public partial class GameView : Node2D
{
	private BoardView _boardView = null!;
	private ConstructionVisuals.BuildMenuView _buildMenuView = null!;
	private IGame _game = null!;
	private InventoryView _inventory = null!;
	private DevConsoleView _devConsole = null!;
	private ActionController _actionController = null!;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_boardView = GetNode<BoardView>("BoardView");
		_buildMenuView = GetNode<ConstructionVisuals.BuildMenuView>("BuildMenuView");
		_inventory = GetNode<InventoryView>("BuildMenuView/TableView");
		_devConsole = GetNode<DevConsoleView>("BuildMenuView/DevConsole");
		_actionController = GetNode<ActionController>("ActionManager");
	}

	public IGameContext CreateGameContext(params IGameComponent[] gameExtensions)
	{
		var result = new GodotGameContext(gameExtensions.Concat([new BaseConstructionsComponent(), new GodotComponent()]).ToArray());
		result.RegisterSingleton(_actionController);
		result.RegisterSingleton(_actionController.AudioController);
		result.RegisterSingleton(_actionController.MouseModeController);
		result.RegisterSingleton(_devConsole.CommandManager);
		return result;
	}
	
	public void Initialize(IGame game)
	{
		_game = game;
		_boardView.Initialize(game.GameContext, game.BaseBoard);
		_buildMenuView.Initialize(game, _boardView.ConstructionPreview);
		_inventory.Initialize(game.GameContext, game.Player.Inventory);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		_game.Update((float)delta);
	}
}
