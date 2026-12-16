using Godot;
using LP.Constructions;
using LP.GameModes;
using LP.GameModes.Classic;
using LP.GodotGame.BoardVisuals;

namespace LP.GodotGame.GameVisuals;

public partial class ClassicGameScene : Node2D
{
	private static readonly PackedScene GameViewScene = GD.Load<PackedScene>(GameView.ResourcePath);
		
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
}
