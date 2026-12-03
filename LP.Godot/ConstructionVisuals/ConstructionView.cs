using System.Drawing;
using Godot;
using LP.GameModes;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;
using LP.GodotGame.Common.Hud;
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
	private IGame? _game;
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
		DestroyAcceptedNode(peopView);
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

	private void AcceptResource(ResourceView resourceView)
	{
		if (_construction is null) throw new ArgumentException("Construction cannot be null here!");
		if (resourceView.Resource is not null)
		{
			_construction.Inventory.Add(resourceView.Resource);
		}
		DestroyAcceptedNode(resourceView);
	}

	public void Initialize(IGame game, IConstruction construction, Node resourceContainer,
		IDictionary<string, PeopView> peopleViews)
	{
		_game = game;
		_construction = construction;
		_resourceContainer = resourceContainer;
		_peopleViews = peopleViews;

		var descriptor = _game.GameContext.Constructions.GetByType(construction.GetType());
		var visual = _game.GameContext.GetService<ConstructionVisualManager>().Get(descriptor.Id);
		_constructionVisualView.Initialize(_game.GameContext, visual);
		visual.Physics.ApplyTo(this);
		visual.Physics.ApplyTo(_acceptanceArea, 0.1f);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_game is null || _construction is null || _resourceContainer is null ||
			_peopleViews is null)
		{
			_game?.GameContext.Logger.SafeError("_Process() was called even though Initialize() was not called yet!");
			return;
		}

		if (_game.GameSettings.ResourcesAreGameObjects && _construction.ProducesPeople && _construction.People.CountElements() > 0)
		{
			var packedScene = GD.Load<PackedScene>("res://PeopVisuals/PeopView.tscn");
			foreach (var peop in _construction.People.Where(p => !_peopleViews.ContainsKey(p.Id)))
			{
				var peopView = packedScene.Instantiate<PeopView>();
				_resourceContainer.AddChild(peopView);
				peopView.Initialize(_game.GameContext, peop);
				peopView.DestroyIfFallsBelow(() => _game.BaseBoard.CalculateMaxY() * BoardView.TileDisplaySize.Y);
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

		if (_game.GameSettings.ResourcesAreGameObjects && _construction.Inventory.CountElements() > 0)
		{
			var packedScene = GD.Load<PackedScene>("res://ResourceVisuals/ResourceView.tscn");
			foreach (var resource in _construction.Inventory)
			{
				var resourceView = packedScene.Instantiate<ResourceView>();
				_resourceContainer.AddChild(resourceView);
				resourceView.Initialize(_game.GameContext, resource);
				resourceView.DestroyIfFallsBelow(() => _game.BaseBoard.CalculateMaxY() * BoardView.TileDisplaySize.Y);
				resourceView.OnDestroy += _ => { GD.Print($"Removed resource view {resource.Id}"); };
				// move from top left to center of the construction
				resourceView.Position = Position + (BoardView.TileDisplaySize / 2).ToVector2();
			}

			_construction.Inventory.Clear();
		}
	}
}
