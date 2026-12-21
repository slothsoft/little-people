using Godot;
using LP.GameModes;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;
using LP.GodotGame.Utils;
using LP.Peops;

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
	private DayNightCycle _dayNightCycle = null!;
	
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
		_dayNightCycle = GetNode<DayNightCycle>("%DayNightCycle");
		
		_selectionView = GetNode<SelectionView>("%SelectionView");
		_constructionStatusView = GetNode<ConstructionVisuals.ConstructionStatusView>("%ConstructionStatusView");
	}

	public IGameContext CreateGameContext(params IGameComponent[] gameExtensions)
	{
		var result = new GodotGameContext(gameExtensions.Concat([
			new BaseConstructionsComponent(), 
			new PeopComponent(),
			new GodotComponent()
		]).ToArray());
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
		
		UpdateDayNightCycle();
	}

	private void UpdateDayNightCycle()
	{
		var min = _game!.BaseBoard.CalculateMinPosition();
		var max = _game!.BaseBoard.CalculateMaxPosition();
		var center = (min + max) / 2;

		const int textureSize = 256;
		_dayNightCycle.OrbitCenter = center.ToVector2() * BoardView.TileDisplaySize.ToVector2();
		_dayNightCycle.OrbitRadius = (max - min).ToVector2() * BoardView.TileDisplaySize.ToVector2();
		_dayNightCycle.SunScale = 2 * Math.Max(_dayNightCycle.OrbitRadius.X, _dayNightCycle.OrbitRadius.Y) / textureSize;
		_dayNightCycle.MoonScale = Math.Min(_dayNightCycle.OrbitRadius.X, _dayNightCycle.OrbitRadius.Y) / textureSize;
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
