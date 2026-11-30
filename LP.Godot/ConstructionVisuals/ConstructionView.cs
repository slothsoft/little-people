using Godot;
using LP.GameModes;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.ResourceVisuals;
using LP.GodotGame.Utils;

namespace LP.GodotGame.ConstructionVisuals;

/// <summary>
/// This shows a single IConstruction. The default size is the same as the tiles in <tt>BoardView</tt>.
/// </summary>
public partial class ConstructionView : StaticBody2D
{
	// initialized in _Ready()
	private ConstructionVisualView _constructionVisualView = null!;
	private Area2D _acceptanceArea = null!;

	// initialized in Initialize()
	private IGameContext? _gameContext;
	private IBoard? _board;
	private IConstruction? _construction;
	private Node? _resourceContainer;
	private IDictionary<string, PeopView>? _peopleViews;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_constructionVisualView = GetNode<ConstructionVisualView>("ConstructionVisualView");
		_acceptanceArea = GetNode<Area2D>("AcceptanceArea");
		_acceptanceArea.BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		// we should always be inside the acceptance area
		if (body == this) return;
		
		// if there is no construction, there is no acceptance
		if (_construction is null) return;

		if (body is PeopView peopView && _construction.NeedsPeople > _construction.People.CountElements())
		{
			// the construction still needs people
			AcceptPeop(peopView);
		}
		
		if (body is ResourceView resourceView && _construction.ConsumesInventory.Length > 0)
		{
			// the construction might need this resource
			AcceptResourceIfPossible(resourceView);
		}
	}

	private void AcceptPeop(PeopView peopView)
	{
		if (_construction is null) throw new ArgumentException("Construction cannot be null here!");
		_construction.People.Add(peopView.Peop);
		peopView.Destroy();
	}
	
	private void AcceptResourceIfPossible(ResourceView resourceView)
	{
		GD.Print("AcceptResourceIfPossible()");
	}

	public void Initialize(IGameContext gameContext, IBoard board, IConstruction construction, Node resourceContainer,
		IDictionary<string, PeopView> peopleViews)
	{
		_gameContext = gameContext;
		_board = board;
		_construction = construction;
		_resourceContainer = resourceContainer;
		_peopleViews = peopleViews;

		var descriptor = gameContext.Constructions.GetByType(construction.GetType());
		var visual = gameContext.GetService<ConstructionVisualManager>().Get(descriptor.Id);
		_constructionVisualView.Initialize(gameContext, visual);
		visual.Physics.ApplyTo(this);
		visual.Physics.ApplyTo(_acceptanceArea, 0.1f);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_gameContext is null || _board is null || _construction is null || _resourceContainer is null ||
			_peopleViews is null)
		{
			_gameContext?.Logger.SafeError("_Process() was called even though Initialize() was not called yet!");
			return;
		}

		if (_construction.ProducesPeople && _construction.People.CountElements() > 0)
		{
			var packedScene = GD.Load<PackedScene>("res://PeopVisuals/PeopView.tscn");
			foreach (var peop in _construction.People.Where(p => !_peopleViews.ContainsKey(p.Id)))
			{
				var peopView = packedScene.Instantiate<PeopView>();
				_resourceContainer.AddChild(peopView);
				peopView.Initialize(_gameContext, peop);
				peopView.DestroyIfFallsBelow(() => _board.CalculateMaxY() * BoardView.TileDisplaySize.Y);
				peopView.OnDestroy += _ =>
				{
					_peopleViews.Remove(peop.Id);
					GD.Print($"Removed people view {peop.Id}");
				};
				// move from top left to center of the construction
				peopView.Position = Position + (BoardView.TileDisplaySize / 2).ToVector2();
				_peopleViews.Add(peop.Id, peopView);
			}
		}

		if (_construction.Inventory.CountElements() > 0)
		{
			var packedScene = GD.Load<PackedScene>("res://ResourceVisuals/ResourceView.tscn");
			foreach (var resource in _construction.Inventory)
			{
				var resourceView = packedScene.Instantiate<ResourceView>();
				_resourceContainer.AddChild(resourceView);
				resourceView.Initialize(_gameContext, resource);
				resourceView.DestroyIfFallsBelow(() => _board.CalculateMaxY() * BoardView.TileDisplaySize.Y);
				resourceView.OnDestroy += _ => { GD.Print($"Removed resource view {resource.Id}"); };
				// move from top left to center of the construction
				resourceView.Position = Position + (BoardView.TileDisplaySize / 2).ToVector2();
			}

			_construction.Inventory.Clear();
		}
	}
}
