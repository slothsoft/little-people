using Godot;
using LP.GodotGame.ResourceVisuals;
using LP.GodotGame.Utils;
using LP.Utils;

namespace LP.GodotGame.ConstructionVisuals;

public partial class ConstructionStatusView : Control
{
	private WindowView _windowView = null!;
	private InventoryView _inputResources = null!;
	private Label _outputLabel = null!;
	private InventoryView _outputResources = null!;
	
	private IGame? _game;
	private ILogger _logger = new GodotLogger().OfType<ConstructionStatusView>();
	private ConstructionVisual? _constructionVisual;

	public IConstruction? Construction
	{
		get;
		set
		{
			field = value;
			if (_windowView is not null)
			{
				UpdateStatusFromConstruction();
			}
		}
	}

	
 
	public override void _Ready()
	{
		_windowView = GetNode<WindowView>("WindowView");
		_inputResources = GetNode<InventoryView>("%InputResources");
		_outputLabel = GetNode<Label>("%OutputLabel");
		_outputResources = GetNode<InventoryView>("%OutputResources");
		
		UpdateStatusFromConstruction();
	}
	
	private void UpdateStatusFromConstruction()
	{
		if (_game is null)
		{
			_logger.SafeError("UpdateStatusFromConstruction() was called even though Initialize() was not called yet!");
			return;
		}
		if (Construction is null)
		{
			// not really a use case I think
			_logger.SafeError("Construction was set to null in UpdateStatusFromConstruction()");
			return;
		}

		var descriptor = _game.GameContext.Constructions.GetByType(Construction!.GetType());
		_constructionVisual = _game.GameContext.GetService<ConstructionVisualManager>().Get(descriptor.Id);
		
		_windowView.Title = _constructionVisual.DisplayName;
		
		_inputResources.AlwaysShowResourceIds = Construction.ConsumesInventory;
		_inputResources.OnlyShowResourceIds = Construction.ConsumesInventory;
		_inputResources.Initialize(_game, Construction.Inventory);
		
		_outputResources.AlwaysShowResourceIds = Construction.ProducesInventory;
		_outputResources.OnlyShowResourceIds = Construction.ProducesInventory;
		_outputResources.Initialize(_game, Construction.Inventory);
		
		var height = CalculateHeight();
		SetSize(new Vector2(200,  height));
	}

	private int CalculateHeight()
	{
		const int lineHeight = 25;
		var result = 3;  // title, separator & input label
		result += Construction?.ConsumesInventory.Length ?? 0; // input resource count
		
		if (_outputLabel.Visible)
		{
			result += 1;  // output label
			result += Construction?.ProducesInventory.Length ?? 0; // output resource count
		}

		return result * lineHeight;
	}

	public void Initialize(IGame game)
	{
		_game = game;
		_logger = game.GameContext.Logger;
		
		// if the resources are game object, they are ejected on creation and hence we don't need the output
		//_outputLabel.Visible = !game.GameSettings.ResourcesAreGameObjects;
		//_outputResources.Visible = !game.GameSettings.ResourcesAreGameObjects;
	}
}
