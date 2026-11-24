using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Utils;
using LP.Utils;

namespace LP.GodotGame.ConstructionVisuals;

/// <summary>
/// This shows a single IConstruction. The default size is the same as the tiles in <tt>BoardView</tt>.
/// </summary>
public partial class ConstructionView : Node2D
{
	private ILogger _logger = null!;
	private ConstructionVisualView _constructionVisualView = null!;
	private IConstruction? _construction;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_constructionVisualView = GetNode<ConstructionVisualView>("ConstructionVisualView");
	}

	public void Initialize(IGameContext gameContext, IConstruction construction)
	{
		_construction = construction;
		_logger = gameContext.Logger.OfType<ConstructionView>();
		
		var descriptor = gameContext.Constructions.GetByType(construction.GetType());
		var visual = gameContext.GetService<ConstructionVisualManager>().Get(descriptor.Id);
		_constructionVisualView.Initialize(gameContext, visual);

		var collisionShape = visual.Physics.Shape.CreateCollisionShape();
		GD.Print($"Position before scale: {collisionShape.Position}");
		collisionShape.Position *= BoardView.TileDisplaySize.ToVector2();
		collisionShape.Scale = BoardView.TileDisplaySize.ToVector2();
		GD.Print($"Position after scale: {collisionShape.Position}");
		collisionShape.DebugColor = new Color(255, 0, 0);
		AddChild(collisionShape);
		GD.Print($"Position after add: {collisionShape.Position}");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_construction is not null && _construction.People.CountElements() > 0 )
		{
			_logger.Warning($"Construction {_construction.People.CountElements()}");
		}
	}
}
