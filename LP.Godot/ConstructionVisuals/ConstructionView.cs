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
	private IGameContext _gameContext = null!;
	private IBoard _board = null!;
	private ConstructionVisualView _constructionVisualView = null!;
	private IConstruction? _construction;
	private Node _resourceContainer = null!;
	private IDictionary<string, PeopView>? _peopleViews;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_constructionVisualView = GetNode<ConstructionVisualView>("ConstructionVisualView");
	}

	public void Initialize(IGameContext gameContext, IBoard board, IConstruction construction, Node resourceContainer, IDictionary<string, PeopView> peopleViews)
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
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_construction is not null)
		{
			
			if (_construction.ProducesPeople && _construction.People.CountElements() > 0)
			{
				var packedScene = GD.Load<PackedScene>("res://PeopVisuals/PeopView.tscn");
				if (_peopleViews is not null)
				{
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
					resourceView.OnDestroy += _ =>
					{
						GD.Print($"Removed resource view {resource.Id}");
					};
					// move from top left to center of the construction
					resourceView.Position = Position + (BoardView.TileDisplaySize / 2).ToVector2();
				}
				_construction.Inventory.Clear();
			}
		}
	}
}
