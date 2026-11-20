using System.Drawing;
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
	private Sprite2D _sprite = null!;
	private IConstruction? _construction;

	[Export] public Vector2 DisplaySize
	{
		get;
		set
		{
			field = value;
			UpdateSize();
		}
	} = RectangleExtensions.ToVector2(BoardView.TileDisplaySize);

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite");

		UpdateSize();
	}

	public void Initialize(IGameContext gameContext, IConstruction construction)
	{
		_construction = construction;

		var descriptor = gameContext.Constructions.GetByType(construction.GetType());
		var visual = gameContext.GetService<ConstructionVisualManager>().Get(descriptor.Id);
		Initialize(gameContext, visual);
	}

	public void Initialize(IGameContext gameContext, ConstructionVisual visual)
	{
		_logger = gameContext.Logger.OfType<ConstructionView>();
		if (_sprite is null)
		{
			_logger.Error("Sprite is null!");
			return;
		}

		_sprite.Texture = visual.Texture;
		
		UpdateSize();
	}
	
	private void UpdateSize()
	{
		if (_sprite is not null)
		{
			_sprite.SetScaledTextureRegion(_sprite.Texture, new Rectangle(0, 0, 256, 256), DisplaySize);
		}
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
