using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;
using LP.GodotGame.Common.Controllers;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.PeopVisuals;
using LP.GodotGame.ResourceVisuals;
using LP.GodotGame.Utils;
using LP.Utils;

namespace LP.GodotGame.ConstructionVisuals;

/// <summary>
/// This shows a single IConstruction. The default size is the same as the tiles in <tt>BoardView</tt>.
/// </summary>
public partial class ConstructionView : StaticBody2D
{
	// initialized in _Ready()
	private ConstructionVisualView _constructionVisualView = null!;
	private Area2D _acceptanceArea = null!;
	private LightOccluder2D _shadowThrower = null!;
	private Container _peopContainer = null!;

	// initialized in Initialize()
	private IGame? _game;
	private ILogger _logger = new GodotLogger();
	private IConstruction? _construction;
	private Node? _resourceContainer;
	private CollisionShape2D? _collisionShape;
	
	public IConstruction? Construction => _construction;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_constructionVisualView = GetNode<ConstructionVisualView>("ConstructionVisualView");
		
		_acceptanceArea = GetNode<Area2D>("AcceptanceArea");
		_acceptanceArea.BodyEntered += OnBodyEntered;
		
		_shadowThrower = GetNode<LightOccluder2D>("ShadowThrower");
		
		_peopContainer= GetNode<Container>("PeopContainer");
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
		
		if (body is ResourceView resourceView && _construction.ConsumesInventory.Contains(resourceView.Resource?.Id))
		{
			// the construction needs this resource
			AcceptResource(resourceView);
		}
	}

	private void AcceptPeop(PeopView peopView)
	{
		if (_construction is null) throw new ArgumentException("Construction cannot be null here!");
		if (peopView.Peop is not null)
		{
			_construction.People.Add(peopView.Peop);
		}
		CallDeferred(nameof(ReparentAcceptedNode), peopView);
	}

	private void ReparentAcceptedNode(PeopView node)
	{
		// reparent and freeze in place
		node.Reparent(_peopContainer);
		node.Static = true;

		// move to correct position
		var bounds = _collisionShape?.Shape.GetRect() ?? new Rect2();
		var targetPosition = new Vector2(
			BoardView.TileDisplaySize.X / 2.0f - BoardView.PeopDisplaySize.X / 2.0f,
			bounds.Position.Y + BoardView.PeopDisplaySize.Y / 2.0f
		);

		// animation and player feedback
		_game?.GameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxSlurp, 2.0f);
		var tween = CreateTween();
		tween.SetParallel(true);

		tween.TweenProperty(node, "rotation", 0f, 0.25f)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.Out);

		tween.TweenProperty(node, "position", targetPosition, 0.25f)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.Out);
	}

	private void AcceptResource(ResourceView resourceView)
	{
		if (_construction is null) throw new ArgumentException("Construction cannot be null here!");
		if (resourceView.Resource is not null)
		{
			_construction.Inventory.Add(resourceView.Resource);
		}
		DestroyAcceptedNode(resourceView);
	}

	private void DestroyAcceptedNode(FallableView node)
	{
		var center = GlobalPosition + BoardView.TileDisplaySize.ToVector2() / 2;

		var tween = CreateTween();
		tween.SetParallel(true);

		tween.TweenProperty(node, "global_position", center, 0.5);
		tween.TweenProperty(node, "scale", Vector2.Zero, 0.5);

		_game?.GameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxSlurp, 2.0f);
		tween.Chain().TweenCallback(Callable.From(node.Destroy));
	}
	
	public void Initialize(IGame game, IConstruction construction, Node resourceContainer)
	{
		_game = game;
		_logger = game.GameContext.Logger;
		_construction = construction;
		_resourceContainer = resourceContainer;
		
		var descriptor = _game.GameContext.Constructions.GetByType(construction.GetType());
		var visual = _game.GameContext.GetService<ConstructionVisualManager>().Get(descriptor.Id);
		
		var tileIndex = construction.GetOrCreateIntProperty(ConstructionVisual.PropertyTileIndex,() => Random.Shared.Next(visual.TileCount));

		_constructionVisualView.Initialize(_game.GameContext, visual, tileIndex);
		_collisionShape = visual.Physics.ApplyTo(this);
		visual.Physics.ApplyTo(_acceptanceArea, 0.1f);
		visual.Physics.ApplyTo(_shadowThrower, -0.3f);
		
		// add listener to remove this view
		game.BaseBoard.OnChange += OnChange;
	}
	
	private void OnChange(BoardChangeEvent boardChange)
	{
		if (boardChange.Type == BoardChangeType.ConstructionRemoved && !_game!.BaseBoard!.FindAllConstructions().Contains(_construction))
		{
			Destroy();
		}
	}
	
	public void Destroy()
	{
		if (IsQueuedForDeletion())
			return;
		
		if (_construction is null || _resourceContainer is null)
		{
			_logger.SafeError("Destroy() was called even though Initialize() was not called yet!");
			return;
		}

		_game?.BaseBoard.OnChange -= OnChange;
		CreatePeopleAsViews(_construction.People);
		CreateResourcesAsViews(_construction.Inventory);
		_resourceContainer.AwakeSleepingFallableViews();
		QueueFree();
	}

	public override void _Process(double delta)
	{
		if (_game is null || _construction is null)
		{
			_logger.SafeError("_Process() was called even though Initialize() was not called yet!");
			return;
		}

		if (_game.GameSettings.ResourcesAreGameObjects && _construction.ProducesPeople && _construction.People.CountElements() > 0)
		{
			CreatePeopleAsViews(_construction.People);
		}

		if (_game.GameSettings.ResourcesAreGameObjects && _construction.Inventory.CountElements() > 0)
		{
			CreateResourcesAsViews(_construction.Inventory);
		}
	}

	private void CreatePeopleAsViews(IEnumerable<IPeop> people)
	{
		if (_game is null || _construction is null)
		{
			_logger.SafeError("CreatePeopleAsViews() was called even though Initialize() was not called yet!");
			return;
		}

		// move from top left to center of the construction
		var position = Position + (BoardView.TileDisplaySize / 2).ToVector2();
		foreach (var _ in _game.GameContext.GetService<PeopViewFactory>().CreatePeopleAsViews(people, position))
		{
			// Enumeration forces view creation
		}
		// _construction.People.Clear(); // one nest can only have 5 peops so do not clear?
	}
	
	private void CreateResourcesAsViews(IEnumerable<IResource> resources)
	{
		if (_game is null || _construction is null)
		{
			_logger.SafeError("CreateResourcesAsViews() was called even though Initialize() was not called yet!");
			return;
		}
		
		// move from top left to center of the construction
		var position = Position + (BoardView.TileDisplaySize / 2).ToVector2();
		_game.GameContext.GetService<ResourceViewFactory>().CreateResourcesAsViews(resources, position).ToArray();
		_construction.Inventory.Clear();		
	}
}
