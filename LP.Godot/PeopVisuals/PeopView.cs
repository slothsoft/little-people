using Godot;
using System.Drawing;
using LP;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Physics;
using LP.GodotGame.PeopVisuals;
using LP.GodotGame.Utils;
using LP.Utils;

public partial class FallableView : RigidBody2D
{
	private int? _maxBoardY = null!;
	private Sprite2D _sprite = null!;
	private ILogger _logger = null!;
	private IPeop? _peop;
	private IDictionary<string, FallableView> _peopleViews = null!;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
	}
	
	public void Initialize(IGameContext gameContext, int maxBoardY, IPeop peop, IDictionary<string, FallableView> peopleViews)
	{
		_maxBoardY = maxBoardY;
		_peop = peop;
		_peopleViews = peopleViews;
		
		_logger = gameContext.Logger.OfType<FallableView>();
		
		var visual = gameContext.GetService<PeopVisualManager>().Find(peop.TypeId);
		visual ??= PeopVisual.Default;

		var displaySize = BoardView.PeopDisplaySize.ToVector2();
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
			_peopleViews.Remove(_peop?.Id ?? string.Empty);
			_logger.Warning("Removed PeopView!");
		}
	}
}
