using Godot;
using LP.GameModes;
using LP.Ui.Tilemaps;

namespace LP.GodotGame.BoardDisplay;

public partial class BoardView : Node2D
{
	internal const int WidthInTiles = 60;
	internal const int HeightInTiles = 120;
	
	internal const int TileDisplayWidth = 32;
	internal const int TileDisplayHeight = 32;
	
	[Export]
	public Godot.Collections.Array<BiomeTileSet> BiomeTileSets { get; set; }
	
	private IBoard _board;
	private DualGridTilemap _tilemap;
	private CameraController _camera;

	private IDictionary<string, BiomeTileSet[]> BiomeToTileSets
	{
		get
		{
			field ??= BiomeTileSets
				.GroupBy(t => t.BiomeId, t => t)
				.ToDictionary(g => g.Key, g => g.ToArray());
			return field!;
		}
	}
	
	public void Initialize(IBoard board)
	{
		_board = board;
		_tilemap = new DualGridTilemap(board)
		{
			ReturnNullForEmpty = true,
		};
		
		DrawBoard();
	}
	
	private void DrawBoard()
	{
		for (var y = 0; y < HeightInTiles; y++)
		{
			for (var x = -WidthInTiles / 2; x < WidthInTiles / 2; x++)
			{
				var position = new TilePosition(x, y);
				
				foreach (var (biomeId, tileSets) in BiomeToTileSets)
				{
					var selectedTileSet = tileSets[CalculateTileSetIndex(tileSets, position)];
					var rect = _tilemap.CalculateSpriteRectangle(
						position,
						biomeId,
						selectedTileSet.Texture.GetWidth(),
						selectedTileSet.Texture.GetHeight()
					);
					
					if (rect is null) continue;

					var sprite = new Sprite2D
					{
						Texture = selectedTileSet.Texture,
						TextureFilter = TextureFilterEnum.LinearWithMipmaps,
						RegionEnabled = true,
						RegionRect = new Rect2(
							rect.Value.X,
							rect.Value.Y,
							rect.Value.Width,
							rect.Value.Height
						),
						Centered = false,
						Position = new Vector2(
							x * TileDisplayWidth,
							y * TileDisplayHeight
						),
						Scale = new Vector2((float) TileDisplayWidth / rect.Value.Width, (float) TileDisplayHeight/ rect.Value.Height),
					};

					AddChild(sprite);
				}
			}
		}
	}

	private static int CalculateTileSetIndex(BiomeTileSet[] tileSets, TilePosition position)
	{
		var tilesetCount = tileSets.Length;
		return (int)((((position.X * 13L + position.Y) * 7L + 87) % tilesetCount + tilesetCount) % tilesetCount);
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_camera = GetNode<CameraController>("Camera2D");
		
		// TODO: these limits work, but are not good enough. revisit them when how to get min and max (x|y) is more clear
		_camera.LimitLeft = -WidthInTiles * TileDisplayWidth;
		_camera.LimitTop = -HeightInTiles * TileDisplayHeight;
		_camera.LimitRight  = WidthInTiles / 2 * TileDisplayWidth;
		_camera.LimitBottom = HeightInTiles * TileDisplayHeight;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
