using Godot;
using LP.Constructions;
using LP.GameModes;
using LP.GameModes.Classic;

namespace LP.GodotGame.BoardVisuals;

public partial class ClassicBoardScene : Node2D
{
	private static readonly PackedScene GameViewScene = GD.Load<PackedScene>("res://BoardVisuals/GameView.tscn");
		
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var landscaper = LandScapers.CreateNewestClassic();
		var board = landscaper.Create(new LandScaperConfig
		{
			WidthInTiles = BoardView.WidthInTiles,
			HeightInTiles = BoardView.HeightInTiles,
		});
		var gameView = GameViewScene.Instantiate<GameView>();
		AddChild(gameView);

		var gameContext = new GameContext(new BaseConstructionsComponent(), new GodotComponent())
		{
			Logger = new GodotLogger(),
		};
		gameView.Initialize(new ClassicGame(gameContext, board));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
