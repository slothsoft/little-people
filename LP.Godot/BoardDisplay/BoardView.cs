using Godot;
using LP.GameModes;
using LP.Ui.Tilemaps;

namespace LP.Godot.BoardDisplay;

public partial class BoardView : Node2D
{
	[Export]
	public Texture2D TileTexture { get; set; }
	
	private IBoard _board;
	private DualGridTilemap _tilemap;

	public void Initialize(IBoard board)
	{
		_board = board;
		_tilemap = new DualGridTilemap(board, Biome.Rocky.Id);
		
		DrawBoard();
	}
	
	private void DrawBoard()
	{
		var tileWidth = TileTexture.GetWidth() / DualGridTilemap.TilesPerWidth;
		var tileHeight = TileTexture.GetHeight() / DualGridTilemap.TilesPerHeight;
		
		for (var y = 0; y < 30; y++)
		{
			for (var x = 0; x < 40; x++)
			{
				var position = new TilePosition(x, y);
				
				
				
				var rect = _tilemap.CalculateSpriteRectangle(
					position,
					TileTexture.GetWidth(),
					TileTexture.GetHeight()
				);

				var sprite = new Sprite2D
				{
					Texture = TileTexture,
					RegionEnabled = true,
					RegionRect = new Rect2(
						rect.X,
						rect.Y,
						rect.Width,
						rect.Height
					),
					Centered = false,
					Position = new Vector2(
						x * rect.Width,
						y * rect.Height
					),
					FlipV = true,
				};

				AddChild(sprite);
			}
		}
	}
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
