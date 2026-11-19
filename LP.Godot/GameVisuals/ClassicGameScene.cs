using Godot;
using LP.Constructions;
using LP.GameModes;
using LP.GameModes.Classic;
using LP.GodotGame.BoardVisuals;

namespace LP.GodotGame.GameVisuals;

public partial class ClassicGameScene : Node2D
{
	private static readonly PackedScene GameViewScene = GD.Load<PackedScene>("res://GameVisuals/GameView.tscn");
		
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

		// TODO: I do not like that the context is created here and not in the GameView
		var gameContext = new GodotGameContext(gameView.MouseModeController, gameView.AudioController,
			new BaseConstructionsComponent(), new GodotComponent());
		gameView.Initialize(new ClassicGame(gameContext, board));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
