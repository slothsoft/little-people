using System.Drawing;
using Godot;
using LP.Constructions;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Editor;
using LP.GodotGame.Utils;
using LP.Utils;

namespace LP.GodotGame.ConstructionVisuals;

/// <summary>
/// This shows a single construction based on itsConstructionVisual alone. The default size is the same as the tiles in <tt>BoardView</tt>.
/// </summary>
[Tool]
public partial class ConstructionVisualView : Node2D
{
	private ILogger _logger = null!;
	private Sprite2D _sprite = null!;
	private int _tileIndex;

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
		
		if (Engine.IsEditorHint())
		{
			var gameContext = EditorGame.CreateGameContext();
			var visual = gameContext.GetService<ConstructionVisualManager>().Get(typeof(Warehouse).GetGameObjectId());
			Initialize(gameContext, visual, 0);
		}
	}

	public void Initialize(IGameContext gameContext, ConstructionVisual visual, int tileIndex)
	{
		_logger = gameContext.Logger.OfType<ConstructionVisualView>();
		if (_sprite is null)
		{
			_logger.Error("Sprite is null!");
			return;
		}
		_sprite.Texture = visual.Texture;
		_tileIndex = tileIndex;
		
		UpdateSize();
	}
	
	private void UpdateSize()
	{
		_sprite?.SetScaledTextureRegion(_sprite.Texture, new Rectangle(_tileIndex * 256, 0, 256, 256), DisplaySize);
	}
}
