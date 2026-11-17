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

	private const int TileMargin = 1;

	[Export]
	public Godot.Collections.Array<BiomeTileSet> BiomeTileSets { get; set; }

	private IBoard _board;
	private DualGridTilemap _tilemap;
	private CameraController _camera;
	private Node2D _tileContainer;

	private int _lastMinTileX = int.MinValue;
	private int _lastMinTileY = int.MinValue;
	private int _lastMaxTileX = int.MinValue;
	private int _lastMaxTileY = int.MinValue;

	private int MinTileX => -WidthInTiles / 2;
	private int MaxTileX => WidthInTiles / 2;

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
		UpdateVisibleTiles();
	}

	private void UpdateVisibleTiles()
	{
		if (_board is null || _tilemap is null || _camera is null || _tileContainer is null)
			return;

		var viewportRect = GetViewport().GetVisibleRect();
		var screenToWorld = GetViewport().GetCanvasTransform().AffineInverse();

		var topLeft = ToLocal(screenToWorld * viewportRect.Position);
		var topRight = ToLocal(screenToWorld * new Vector2(viewportRect.End.X, viewportRect.Position.Y));
		var bottomLeft = ToLocal(screenToWorld * new Vector2(viewportRect.Position.X, viewportRect.End.Y));
		var bottomRight = ToLocal(screenToWorld * viewportRect.End);

		var minWorldX = Mathf.Min(topLeft.X, topRight.X, bottomLeft.X, bottomRight.X);
		var minWorldY = Mathf.Min(topLeft.Y, topRight.Y, bottomLeft.Y, bottomRight.Y);
		var maxWorldX = Mathf.Max(topLeft.X, topRight.X, bottomLeft.X, bottomRight.X);
		var maxWorldY = Mathf.Max(topLeft.Y, topRight.Y, bottomLeft.Y, bottomRight.Y);

		var minTileX = Mathf.Max(
			MinTileX,
			Mathf.FloorToInt(minWorldX / TileDisplayWidth) - TileMargin
		);
		var minTileY = Mathf.Max(
			0,
			Mathf.FloorToInt(minWorldY / TileDisplayHeight) - TileMargin
		);
		var maxTileX = Mathf.Min(
			MaxTileX,
			Mathf.CeilToInt(maxWorldX / TileDisplayWidth) + TileMargin
		);
		var maxTileY = Mathf.Min(
			HeightInTiles,
			Mathf.CeilToInt(maxWorldY / TileDisplayHeight) + TileMargin
		);

		if (minTileX == _lastMinTileX
			&& minTileY == _lastMinTileY
			&& maxTileX == _lastMaxTileX
			&& maxTileY == _lastMaxTileY)
			return;

		_lastMinTileX = minTileX;
		_lastMinTileY = minTileY;
		_lastMaxTileX = maxTileX;
		_lastMaxTileY = maxTileY;

		ClearTiles();

		for (var y = minTileY; y < maxTileY; y++)
		{
			for (var x = minTileX; x < maxTileX; x++)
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
						RegionRect = new Rect2(rect.X, rect.Y, rect.Width, rect.Height),
						Centered = false,
						Position = new Vector2(
							x * TileDisplayWidth,
							y * TileDisplayHeight
						),
						Scale = new Vector2(
							(float)TileDisplayWidth / rect.Width,
							(float)TileDisplayHeight / rect.Height
						),
					};

					_tileContainer.AddChild(sprite);
				}
			}
		}
	}

	private void ClearTiles()
	{
		foreach (var child in _tileContainer.GetChildren())
		{
			_tileContainer.RemoveChild(child);
			child.QueueFree();
		}
	}

	private static int CalculateTileSetIndex(BiomeTileSet[] tileSets, TilePosition position)
	{
		var tilesetCount = tileSets.Length;
		return (int)((((position.X * 13L + position.Y) * 7L + 87) % tilesetCount + tilesetCount) % tilesetCount);
	}

	public override void _Ready()
	{
		_camera = GetNode<CameraController>("Camera2D");

		_tileContainer = new Node2D
		{
			Name = "VisibleTiles"
		};
		AddChild(_tileContainer);

		_camera.LimitLeft = MinTileX * TileDisplayWidth;
		_camera.LimitTop = 0;
		_camera.LimitRight = MaxTileX * TileDisplayWidth;
		_camera.LimitBottom = HeightInTiles * TileDisplayHeight;
	}

	public override void _Process(double delta)
	{
		UpdateVisibleTiles();
	}
}
