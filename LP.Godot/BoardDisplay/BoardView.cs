using Godot;
using Godot.Collections;
using LP.GameModes;
using LP.Ui.Tilemaps;

namespace LP.GodotGame.BoardDisplay;

public partial class BoardView : Node2D
{
	internal const int WidthInTiles = 60;
	internal const int HeightInTiles = 120;

	private static readonly TilePosition TileDisplaySize = new(32, 32);
	private static readonly TilePosition CameraBorderInTiles = new(5, 5);
	private static readonly TilePosition RenderDistanceInTiles = new(-3, -3);

	private const int TileMargin = 1;

	[Export] 
	public Array<BiomeTileSet> BiomeTileSets { get; set; } = null!;

	private IBoard? _board;
	private DualGridTilemap? _tilemap;
	private CameraController? _camera;
	private Node2D? _tileContainer;

	private int _lastMinTileX = int.MinValue;
	private int _lastMinTileY = int.MinValue;
	private int _lastMaxTileX = int.MinValue;
	private int _lastMaxTileY = int.MinValue;

	private int MinTileX => -WidthInTiles;
	private int MaxTileX => WidthInTiles;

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

		UpdateCameraLimits();
		UpdateVisibleTiles();
	}

	private void UpdateCameraLimits()
	{
		if (_board is null || _camera is null)
		{
			GD.Print($"[BoardView] UpdateCameraLimits() was called even though camera was null!");
			return;
		}
		
		var min = _board.CalculateMinPosition();
		var max = _board.CalculateMaxPosition();
		
		
		GD.Print($"Board limits: {min} > {max}");
		
		_camera!.LimitLeft = (min.X - CameraBorderInTiles.X) * TileDisplaySize.X;
		_camera.LimitTop = (min.Y - CameraBorderInTiles.Y) * TileDisplaySize.Y;
		_camera.LimitRight = (max.X + CameraBorderInTiles.X) * TileDisplaySize.X;
		_camera.LimitBottom = (max.Y + CameraBorderInTiles.Y) * TileDisplaySize.Y;
	}

	private void UpdateVisibleTiles()
	{
		if (_board is null || _tilemap is null || _camera is null || _tileContainer is null)
		{
			GD.Print($"[BoardView] UpdateVisibleTiles() was called even though board was null!");
			return;
		}

		var viewportRect = GetViewport().GetVisibleRect();
		var screenToWorld = GetViewport().GetCanvasTransform().AffineInverse();

		var topLeft = ToLocal(screenToWorld * viewportRect.Position);
		var topRight = ToLocal(screenToWorld * new Vector2(viewportRect.End.X, viewportRect.Position.Y));
		var bottomLeft = ToLocal(screenToWorld * new Vector2(viewportRect.Position.X, viewportRect.End.Y));
		var bottomRight = ToLocal(screenToWorld * viewportRect.End);

		var minWorldX = Mathf.Min(Mathf.Min(topLeft.X, topRight.X), Mathf.Min(bottomLeft.X, bottomRight.X));
		var minWorldY = Mathf.Min(Mathf.Min(topLeft.Y, topRight.Y), Mathf.Min(bottomLeft.Y, bottomRight.Y));
		var maxWorldX = Mathf.Max(Mathf.Max(topLeft.X, topRight.X), Mathf.Max(bottomLeft.X, bottomRight.X));
		var maxWorldY = Mathf.Max(Mathf.Max(topLeft.Y, topRight.Y), Mathf.Max(bottomLeft.Y, bottomRight.Y));

		var minTileX = Mathf.Max(
			MinTileX,
			Mathf.FloorToInt(minWorldX / TileDisplaySize.X) - TileMargin
		) - RenderDistanceInTiles.X;
		var minTileY = Mathf.Max(
			0,
			Mathf.FloorToInt(minWorldY / TileDisplaySize.Y) - TileMargin
		) - RenderDistanceInTiles.Y;
		var maxTileX = Mathf.Min(
			MaxTileX,
			Mathf.CeilToInt(maxWorldX / TileDisplaySize.X) + TileMargin
		) + RenderDistanceInTiles.X;
		var maxTileY = Mathf.Min(
			HeightInTiles,
			Mathf.CeilToInt(maxWorldY / TileDisplaySize.Y) + TileMargin
		) + RenderDistanceInTiles.Y;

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
							x * TileDisplaySize.X,
							y * TileDisplaySize.Y
						),
						Scale = new Vector2(
							(float)TileDisplaySize.X / rect.Value.Width,
							(float)TileDisplaySize.Y / rect.Value.Height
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
	}

	public override void _Process(double delta)
	{
		UpdateVisibleTiles();
	}
}
