using Godot;
using LP.Constructions;
using LP.GodotGame.BoardVisuals;

namespace LP.GodotGame.GameVisuals;

public partial class GameView : Node2D
{
	public const string ResourcePath = "res://GameVisuals/GameView.tscn";
	
	// set in _Ready()
	private BoardView _boardView = null!;
	private ConstructionVisuals.BuildMenuView _buildMenuView = null!;
	private ResourceVisuals.InventoryView _inventory = null!;
	private Common.Hud.DevConsole.DevConsoleView _devConsole = null!;
	private ActionController _actionController = null!;
	private DemolishConstruction _demolishConstruction = null!;
	
	private SelectionView _selectionView = null!;
	private ConstructionVisuals.ConstructionStatusView _constructionStatusView = null!;
	
	// set in Initialize()
	private IGame? _game;
	
	public override void _Ready()
	{
		_boardView = GetNode<BoardView>("BoardView");
		_buildMenuView = GetNode<ConstructionVisuals.BuildMenuView>("BuildMenuView");
		_inventory = GetNode<ResourceVisuals.InventoryView>("BuildMenuView/TableView");
		_devConsole = GetNode<Common.Hud.DevConsole.DevConsoleView>("BuildMenuView/DevConsole");
		_actionController = GetNode<ActionController>("ActionManager");
		_demolishConstruction = GetNode<DemolishConstruction>("BuildMenuView/DestroyConstruction");
		
		_selectionView = GetNode<SelectionView>("%SelectionView");
		_constructionStatusView = GetNode<ConstructionVisuals.ConstructionStatusView>("%ConstructionStatusView");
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
		_boardView.Initialize(game);
		_buildMenuView.Initialize(game, _boardView.ConstructionPreview);
		_inventory.Initialize(game, game.Player.Inventory);
		_demolishConstruction.Initialize(game);
		_actionController.MouseModeController.DefaultMouseMode = new SelectGameObjectsMouseMode(game, _selectionView, _constructionStatusView);
		_constructionStatusView.Initialize(game);
	}

	public override void _Process(double delta)
	{
		_game?.Update((float)delta);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
		{
			if (keyEvent.PhysicalKeycode == Key.Quoteleft)
			{
				_devConsole.Visible =  !_devConsole.Visible;
			}
		}
	}
}
