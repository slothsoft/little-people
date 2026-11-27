using Godot;
using LP.GodotGame.Physics;
using LP.GodotGame.ResourceVisuals;

namespace LP.GodotGame.ConstructionVisuals;

/// <summary>
/// This shows a single IConstruction. The default size is the same as the tiles in <tt>BoardView</tt>.
/// </summary>
public partial class ConstructionView : StaticBody2D
{
	private IGameContext _gameContext = null!;
	private ConstructionVisualView _constructionVisualView = null!;
	private IConstruction? _construction;
	private Node _resourceContainer = null!;
	private IDictionary<string, PeopView>? _peopleViews;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_constructionVisualView = GetNode<ConstructionVisualView>("ConstructionVisualView");
	}

	public void Initialize(IGameContext gameContext, IConstruction construction, Node resourceContainer, IDictionary<string, PeopView> peopleViews)
	{
		_gameContext = gameContext;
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
					GD.Print(string.Join(", ", _construction.People.Select(p => p.Id + " -> " + p.Count)));
					foreach (var peop in _construction.People.Where(p => !_peopleViews.ContainsKey(p.Id)))
					{
						var peopView = packedScene.Instantiate<PeopView>();
						_resourceContainer.AddChild(peopView);
						peopView.Initialize(_gameContext, peop);
						peopView.Position = Position;
						_peopleViews.Add(peop.Id, peopView);
						GD.Print($"added {peop.Id}");
						GD.Print(_peopleViews.Count + " PeopViews present");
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
					resourceView.Position = Position;
				}
				_construction.Inventory.Clear();
			}
		}
	}
}
