using Godot;
using Godot.Collections;
using LP.GodotGame.Common.Hud.DevConsole;
using LP.GodotGame.ConstructionVisuals;
using LP.GodotGame.Editor;
using LP.GodotGame.GameVisuals;
using LP.GodotGame.PeopVisuals;
using LP.GodotGame.ResourceVisuals;
using LP.GodotGame.Utils;
using LP.Ui.DevConsole;
using LP.Ui.Tilemaps;
using LP.Utils;

namespace LP.GodotGame.BoardVisuals;

[Tool]
public partial class BoardView : Node2D
{
	internal const int WidthInTiles = 60;
	internal const int HeightInTiles = 120;

	internal static readonly TilePosition TileDisplaySize = new(32, 32);
	internal static readonly TilePosition ResourceDisplaySize = TileDisplaySize / 2;
	internal static readonly TilePosition PeopDisplaySize = TileDisplaySize / 2;
	
	private static readonly TilePosition CameraBorderInTiles = new(5, 5);
	private static readonly TilePosition RenderDistanceInTiles = new(3, 3);

	[Export] 
	public Array<BiomeTileSet>? BiomeTileSets { get; set; }

	// set in _Ready()
	private CameraController _camera = null!;
	public ConstructionVisualView ConstructionPreview { get; private set; } = null!;
	private DebugGridView _debugGrid = null!;
	private Node2D _backgroundTileContainer = null!;
	private Node2D _tileContainer = null!;
	private Node2D _tileKindsContainer = null!;
	private Node2D _constructionContainer = null!;
	private Node2D _resourceContainer = null!;
	
	// set in Initialize()
	private IGame? _game;
	private IBoard? _board;
	private ILogger? _logger;
	private DualGridTilemap? _tilemap;

	private TilePosition _lastMinTilePosition = new(int.MinValue, int.MinValue);
	private TilePosition _lastMaxTilePosition = new(int.MinValue, int.MinValue);
	
	private IDictionary<string, BiomeTileSet[]> BiomeToTileSets
	{
		get
		{
			if (BiomeTileSets == null) throw new ArgumentException("BiomeTileSets was not initialized!");
			field ??= BiomeTileSets
				.GroupBy(t => t.BiomeId, t => t)
				.ToDictionary(g => g.Key, g => g.ToArray());
			return field!;
		}
	}

	public override void _Ready()
	{
		_camera = GetNode<CameraController>("Camera2D");
		ConstructionPreview = GetNode<ConstructionVisualView>("ConstructionPreview");
		_debugGrid = GetNode<DebugGridView>("DebugGridView");
		
		_backgroundTileContainer = new Node2D
		{
			Name = "BackgroundTiles",
			ZIndex = -50,
		};
		AddChild(_backgroundTileContainer);
		
		_tileContainer = new Node2D
		{
			Name = "VisibleTiles",
		};
		AddChild(_tileContainer);
		
		_tileKindsContainer = new Node2D
		{
			Name = "VisibleTileKinds",
			ZIndex = 50,
		};
		AddChild(_tileKindsContainer);
		
		_constructionContainer = new Node2D
		{
			Name = "VisibleConstructions",
			ZIndex = 100,
		};
		AddChild(_constructionContainer);
		
		_resourceContainer = new Node2D
		{
			Name = "VisibleResources",
			ZIndex = 200,
		};
		AddChild(_resourceContainer);
		
		if (Engine.IsEditorHint())
		{
			InitializeEditorGame();
		}
	}

	private void InitializeEditorGame()
	{
		Initialize(new EditorGame());
	}

	public void Initialize(IGame game)
	{
		_game = game;
		_logger = game.GameContext.Logger.OfType<BoardView>();
		_board = game.BaseBoard;
		_board.OnChange += _ => UpdateVisibleTiles(true);
		_tilemap = new DualGridTilemap(_board)
		{
			ReturnNullForEmpty = true,
		};
		
		// prepare debug grid command
		_debugGrid.Initialize(_board);

		// update command manager from board
		var commandManager = _game.GameContext.GetService<CommandManager>();
		commandManager.Register(new Node2DVisibilityCommand("debuggrid", "debug grid", _debugGrid));
		commandManager.Register(new SandboxCommand(game));

		// update services from board
		var godotContext = (GodotGameContext)game.GameContext;
		godotContext.RegisterSingleton(new ResourceViewFactory(game, _resourceContainer));
		godotContext.RegisterSingleton(new PeopViewFactory(game, _resourceContainer));
		
		UpdateCameraLimits();
		UpdateVisibleTiles();
		
		// we only need to do this once
		_constructionContainer.ClearChildren();
		CreateConstructionsForViewPort();
		
		// because we can listen directly to the events
		_game.BaseBoard.OnChange += e =>
		{
			if (e.Type == BoardChangeType.ConstructionAdded)
			{
				var newConstruction = game.BaseBoard.FindAllConstructionPlacements()
					.SingleOrDefault(c => c.Position == e.Position);
				if (newConstruction is null)
				{
					_logger.Error(
						$"There was an {BoardChangeType.ConstructionAdded} event but no construction found at position {e.Position}!");
				}
				else
				{
					CreateConstructionPlacement(newConstruction);
				}
			}
		};
	}

	private void UpdateCameraLimits()
	{
		if (_board is null)
		{
			_logger.SafeError("UpdateCameraLimits() was called even though board was null!");
			return;
		}
		
		var min = _board.CalculateMinPosition();
		var max = _board.CalculateMaxPosition();
		
		_camera.LimitLeft = (min.X - CameraBorderInTiles.X) * TileDisplaySize.X;
		_camera.LimitTop = (min.Y - CameraBorderInTiles.Y) * TileDisplaySize.Y;
		_camera.LimitRight = (max.X + CameraBorderInTiles.X) * TileDisplaySize.X;
		_camera.LimitBottom = (max.Y + CameraBorderInTiles.Y) * TileDisplaySize.Y;
	}

	private void UpdateVisibleTiles(bool force = false)
	{
		if (_board is null || _tilemap is null)
		{
			if (Engine.IsEditorHint())
			{
				// for some ungodly reason, the board gets lost in the editor
				InitializeEditorGame();
			} else {
				_logger.SafeError("UpdateVisibleTiles() was called even though board was null!");
			}
			return;
		}
		
		var (minTile, maxTile) = CalculateViewportTilePosition();
		if (!force && minTile == _lastMinTilePosition && maxTile == _lastMaxTilePosition)
		{
			return;
		}

		_lastMinTilePosition = minTile;
		_lastMaxTilePosition = maxTile;
		
		_backgroundTileContainer.ClearChildren();
		CreateTilesForViewPort(_backgroundTileContainer, minTile, maxTile, modulate: true, new Vector2(-0.8f, 0.1f));
		
		_tileContainer.ClearChildren();
		CreateTilesForViewPort(_tileContainer, minTile, maxTile);
		
		_tileKindsContainer.ClearChildren();
		CreateTileKindsForViewPort(_tileKindsContainer, minTile, maxTile);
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
	
	private void CreateTilesForViewPort(Node2D parent, TilePosition minTile, TilePosition maxTile, bool modulate = false, Vector2 ? offset = null)
	{
		offset ??= Vector2.Zero; // 1 means 1 tile, 0.5 means half a tile
		
		for (var y = minTile.Y; y < maxTile.Y; y++)
		{
			for (var x = minTile.X; x < maxTile.X; x++)
			{
				var position = new TilePosition(x, y);

				foreach (var biomeId in BiomeToTileSets.Keys)
				{
					var selectedTileSet = CalculateTileSet(biomeId, position);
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
							(x + 0.5f + offset.Value.X) * TileDisplaySize.X,
							(y + 0.5f + offset.Value.Y) * TileDisplaySize.Y
						),
						Modulate = modulate ? selectedTileSet.ModulateColorForBackground : Colors.White,
					};
					sprite.SetScaledTextureRegion(selectedTileSet.Texture, rect.Value, TileDisplaySize.ToVector2());

					/*
					if (modulate && _game!.BaseBoard.GetBiome(x - 1, y).Id == Biome.Air.Id)
					{
						// it needs more logic than that if only the visible left side should be sheared
						const float shear = -0.03f;
						sprite.Transform = new Transform2D(
							new Vector2(sprite.Scale.X, shear),						// shear the horizontal axis
							new Vector2(0, sprite.Scale.Y),							// vertical axis remains as is
							sprite.Position + new Vector2(0, - shear * TileDisplaySize.Y)
						);
					} 
					*/

					parent.AddChild(sprite);
				}
			}
		}
	}

	private BiomeTileSet CalculateTileSet(string biomeId, TilePosition position)
	{
		if (!BiomeToTileSets.TryGetValue(biomeId, out var tileSets))
		{
			throw new ArgumentException($"Could not find biome with ID \"{biomeId}\"! Found IDs {string.Join(", ", BiomeToTileSets.Keys)}");
		}
		return tileSets[CalculateTileSetIndex(tileSets, position)];
	}

	private static int CalculateTileSetIndex(BiomeTileSet[] tileSets, TilePosition position)
	{
		var tilesetCount = tileSets.Length;
		return (int)((((position.X * 13L + position.Y) * 7L + 87) % tilesetCount + tilesetCount) % tilesetCount);
	}
	
	private void CreateConstructionsForViewPort()
	{
		foreach (var constructionInfo in _board!.FindAllConstructionPlacements())
		{
			CreateConstructionPlacement(constructionInfo);
		} 
	}

	private void CreateConstructionPlacement(ConstructionPlacement constructionPlacement)
	{
		if (_game is null)
		{
			_logger.SafeError("CreateConstructionsForViewPort() was called even though game was null!");
			return;
		}
		
		var position = constructionPlacement.Position.ToWorldPosition();
		var constructionView = GD.Load<PackedScene>("res://ConstructionVisuals/ConstructionView.tscn").Instantiate<ConstructionView>();
		_constructionContainer.AddChild(constructionView);
		constructionView.Initialize(_game!, constructionPlacement.Construction, _resourceContainer);
		constructionView.Position = new Vector2( 
			position.X * TileDisplaySize.X,
			position.Y * TileDisplaySize.Y
		);
	}
	
	private void CreateTileKindsForViewPort(Node2D parent, TilePosition minTile, TilePosition maxTile)
	{
		for (var y = minTile.Y; y < maxTile.Y; y++)
		{
			for (var x = minTile.X; x < maxTile.X; x++)
			{
				var position = new TilePosition(x, y);
				var tileKind = _board?.GetTileKind(position) ?? TileKind.Nothing;
				if (tileKind == TileKind.Nothing)
				{
					continue;
				}
				var biome = _board?.GetBiome(position);
				var selectedTileSet = CalculateTileSet(biome!.Value.Id, position);
				var rect = _tilemap!.CalculateTileKindRectangle(
					tileKind,
					selectedTileSet.Texture.GetWidth(),
					selectedTileSet.Texture.GetHeight()
				);
				var sprite = new Sprite2D
				{
					TextureFilter = TextureFilterEnum.LinearWithMipmaps,
					Centered = false,
					Position = new Vector2(
						x * TileDisplaySize.X,
						y * TileDisplaySize.Y
					),
				};
				sprite.SetScaledTextureRegion(selectedTileSet.Texture, rect, TileDisplaySize.ToVector2());

				parent.AddChild(sprite);
			}
		}
	}

	public override void _Process(double delta)
	{
		UpdateVisibleTiles();
	}
}
