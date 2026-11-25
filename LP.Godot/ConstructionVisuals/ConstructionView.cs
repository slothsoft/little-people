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

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_constructionVisualView = GetNode<ConstructionVisualView>("ConstructionVisualView");
	}

	public void Initialize(IGameContext gameContext, IConstruction construction, Node resourceContainer)
	{
		_gameContext = gameContext;
		_construction = construction;
		_resourceContainer = resourceContainer;
		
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
			var packedScene = GD.Load<PackedScene>("res://ResourceVisuals/ResourceView.tscn");
			
			if (_construction.People.CountElements() > 0)
			{
				var resourceView = packedScene.Instantiate<ResourceView>();
				_resourceContainer.AddChild(resourceView);
				resourceView.Initialize(_gameContext, new Resource("peop", 1));
				resourceView.Position = Position;
				_construction.People.Clear();
			}
			
			if (_construction.Inventory.CountElements() > 0)
			{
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
