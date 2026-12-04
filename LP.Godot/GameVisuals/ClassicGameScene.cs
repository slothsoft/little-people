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
		var landscaper = LandScapers.CreateNewest();
		var board = landscaper.CreateBoard<ClassicBoard>(new LandScaperConfig
		{
			WidthInTiles = BoardView.WidthInTiles,
			HeightInTiles = BoardView.HeightInTiles,
		});
		var gameView = GameViewScene.Instantiate<GameView>();
		AddChild(gameView);

		gameView.Initialize(new ClassicGame(gameView.CreateGameContext(new ClassicConstructionsComponent()), board));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
