using Godot;
using LP.GameModes;
using LP.Ui.Tilemaps;

namespace LP.GodotGame.BoardDisplay;

public partial class BoardView : Node2D
{
	internal const int WidthInTiles = 60;
	internal const int HeightInTiles = 120;
	
	[Export]
	public Godot.Collections.Array<BiomeTileSet> BiomeTileSets { get; set; }
	
	private IBoard _board;
	private DualGridTilemap _tilemap;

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
		_tilemap = new DualGridTilemap(board);
		
		DrawBoard();
	}
	
	private void DrawBoard()
	{
		const int displayWidth = 32;
		const int displayHeight = 32;
		
		for (var y = 0; y < HeightInTiles; y++)
		{
			for (var x = -WidthInTiles; x < WidthInTiles; x++)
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

					var sprite = new Sprite2D
					{
						Texture = selectedTileSet.Texture,
						TextureFilter = TextureFilterEnum.LinearWithMipmaps,
						RegionEnabled = true,
						RegionRect = new Rect2(
							rect.X,
							rect.Y,
							rect.Width,
							rect.Height
						),
						Centered = false,
						Position = new Vector2(
							x * displayWidth,
							y * displayHeight
						),
						Scale = new Vector2((float) displayWidth / rect.Width, (float) displayHeight/ rect.Height),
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
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
