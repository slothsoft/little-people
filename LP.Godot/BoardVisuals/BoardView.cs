using Godot;
using Godot.Collections;
using LP.GameModes;
using LP.GodotGame.ConstructionVisuals;
using LP.GodotGame.Utils;
using LP.Ui.Tilemaps;
using LP.Utils;

namespace LP.GodotGame.BoardVisuals;

public partial class BoardView : Node2D
{
	private static readonly PackedScene ConstructionViewScene = GD.Load<PackedScene>("res://ConstructionVisuals/ConstructionView.tscn");
	
	internal const int WidthInTiles = 60;
	internal const int HeightInTiles = 120;

	internal static readonly TilePosition TileDisplaySize = new(32, 32);
	private static readonly TilePosition CameraBorderInTiles = new(5, 5);
	private static readonly TilePosition RenderDistanceInTiles = new(3, 3);

	[Export] 
	public Array<BiomeTileSet> BiomeTileSets { get; set; } = null!;

	private ILogger _logger = null!;
	private IGameContext _gameContext = null!;
	private IBoard? _board;
	private DualGridTilemap? _tilemap;
	private CameraController? _camera;
	private Node2D _tileContainer = null!;
	private Node2D _constructionContainer = null!;

	private TilePosition _lastMinTilePosition = new(int.MinValue, int.MinValue);
	private TilePosition _lastMaxTilePosition = new(int.MinValue, int.MinValue);
	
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

	public ConstructionView ConstructionPreview { get; private set; } = null!;

	public override void _Ready()
	{
		_camera = GetNode<CameraController>("Camera2D");
		ConstructionPreview = GetNode<ConstructionView>("ConstructionPreview");
			
		_tileContainer = new Node2D
		{
			Name = "VisibleTiles",
		};
		AddChild(_tileContainer);
		
		_constructionContainer = new Node2D
		{
			Name = "VisibleConstructions",
			ZIndex = 10,
		};
		AddChild(_constructionContainer);
	}
	
	public void Initialize(IGameContext gameContext, IBoard board)
	{
		_logger = gameContext.Logger.OfType<BoardView>();
		_gameContext = gameContext;
		_board = board;
		_board.Changed += _ => UpdateVisibleTiles();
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
			_logger.Error("UpdateCameraLimits() was called even though camera was null!");
			return;
		}
		
		var min = _board.CalculateMinPosition();
		var max = _board.CalculateMaxPosition();
		
		_camera!.LimitLeft = (min.X - CameraBorderInTiles.X) * TileDisplaySize.X;
		_camera.LimitTop = (min.Y - CameraBorderInTiles.Y) * TileDisplaySize.Y;
		_camera.LimitRight = (max.X + CameraBorderInTiles.X) * TileDisplaySize.X;
		_camera.LimitBottom = (max.Y + CameraBorderInTiles.Y) * TileDisplaySize.Y;
	}

	private void UpdateVisibleTiles()
	{
		if (_board is null || _tilemap is null || _camera is null || _tileContainer is null)
		{
			_logger.Error("UpdateCameraLimits() was called even though camera was null!");
			return;
		}

		var (minTile, maxTile) = CalculateViewportTilePosition();
		if (minTile == _lastMinTilePosition && maxTile == _lastMaxTilePosition)
		{
			return;
		}

		_lastMinTilePosition = minTile;
		_lastMaxTilePosition = maxTile;
		
		ClearTiles();
		CreateTilesForViewPort(minTile, maxTile);
		
		ClearConstructions();
		CreateConstructionsForViewPort(minTile, maxTile);
	}

	private (TilePosition Min, TilePosition Max) CalculateViewportTilePosition()
	{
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

		var minTileX = Mathf.FloorToInt(minWorldX / TileDisplaySize.X);
		var minTileY = Mathf.FloorToInt(minWorldY / TileDisplaySize.Y);
		var maxTileX = Mathf.CeilToInt(maxWorldX / TileDisplaySize.X);
		var maxTileY = Mathf.CeilToInt(maxWorldY / TileDisplaySize.Y);

		var min = new TilePosition(minTileX, minTileY) - RenderDistanceInTiles;
		var max = new TilePosition(maxTileX, maxTileY) + RenderDistanceInTiles;
		return (min, max);

	}

	private void ClearTiles()
	{
		foreach (var child in _constructionContainer.GetChildren())
		{
			_tileContainer.RemoveChild(child);
			child.QueueFree();
		}
	}
	
	private void CreateTilesForViewPort(TilePosition minTile, TilePosition maxTile)
	{
		for (var y = minTile.Y; y < maxTile.Y; y++)
		{
			for (var x = minTile.X; x < maxTile.X; x++)
			{
				var position = new TilePosition(x, y);

				foreach (var (biomeId, tileSets) in BiomeToTileSets)
				{
					var selectedTileSet = tileSets[CalculateTileSetIndex(tileSets, position)];
					var rect = _tilemap!.CalculateSpriteRectangle(
						position,
						biomeId,
						selectedTileSet.Texture.GetWidth(),
						selectedTileSet.Texture.GetHeight()
					);
					
					if (rect is null) continue;

					var sprite = new Sprite2D
					{
						TextureFilter = TextureFilterEnum.LinearWithMipmaps,
						Centered = false,
						Position = new Vector2(
							x * TileDisplaySize.X,
							y * TileDisplaySize.Y
						),
					};
					sprite.SetScaledTextureRegion(selectedTileSet.Texture, rect.Value, TileDisplaySize.ToVector2());

					_tileContainer.AddChild(sprite);
				}
			}
		}
	}

	private static int CalculateTileSetIndex(BiomeTileSet[] tileSets, TilePosition position)
	{
		var tilesetCount = tileSets.Length;
		return (int)((((position.X * 13L + position.Y) * 7L + 87) % tilesetCount + tilesetCount) % tilesetCount);
	}
	
	private void ClearConstructions()
	{
		foreach (var child in _constructionContainer.GetChildren())
		{
			_constructionContainer.RemoveChild(child);
			child.QueueFree();
		}
	}
	
	private void CreateConstructionsForViewPort(TilePosition minConstruction, TilePosition maxConstruction)
	{
		var visualManager = _gameContext.Services.GetSingleton<ConstructionVisualManager>();
		
		foreach (var constructionInfo in _board!.FindConstructionInfos(minConstruction, maxConstruction - minConstruction))
		{
			var position = constructionInfo.Position.ToWorldPosition();
			var constructionView = ConstructionViewScene.Instantiate<ConstructionView>();
			AddChild(constructionView);
			
			constructionView.Position = new Vector2(
				position.X * TileDisplaySize.X,
				position.Y * TileDisplaySize.Y
			);

			var id = constructionInfo.Construction.GetType().FullName;
			var visual = visualManager.FindAll().SingleOrDefault(d => d.Id == id);
			if (visual is null)
			{
				_gameContext.Logger.Error($"Visual not found: {id}");
				continue;
			}
			constructionView.Initialize(_gameContext, visual);
		} 
	}
	
	public override void _Process(double delta)
	{
		UpdateVisibleTiles();
	}
}
