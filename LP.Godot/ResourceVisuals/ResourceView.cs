using System.Drawing;
using Godot;
using LP.GameModes;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.Utils;
using LP.Utils;

namespace LP.GodotGame.ResourceVisuals;

public partial class ResourceView : RigidBody2D
{
	private Sprite2D _sprite = null!;
	private IGameContext _gameContext = null!;
	private int? _maxBoardY = null!;
	private ILogger _logger = null!;
	private IResource? _resource;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
	}
	
	public void Initialize(IGameContext gameContext, int maxBoardY, IResource resource)
	{
		_gameContext = gameContext;
		_maxBoardY = maxBoardY;
		_resource = resource;
		
		_logger = gameContext.Logger.OfType<ResourceView>();
		
		var visual = gameContext.GetService<ResourceVisualManager>().Find(resource.Id);
		visual ??= ResourceVisual.Default;
		
		var displaySize = BoardView.ResourceDisplaySize.ToVector2();
		_sprite.SetScaledTextureRegion(visual.Texture, new Rectangle(0, 0, 128, 128), displaySize);
		visual.Physics.ApplyTo(this, displaySize);
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_maxBoardY is not null && Position.Y > _maxBoardY * 2)
		{
			// just to be on the safe side we only remove the view after it is more than double the y down
			QueueFree();
		}
	}
}
