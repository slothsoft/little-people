using Godot;
using LP.GameModes;
using LP.GameModes.Tumble;
using LP.GodotGame.BoardVisuals;

namespace LP.GodotGame.GameVisuals;

public partial class TumbleGameScene : Node2D
{
	private static readonly PackedScene GameViewScene = GD.Load<PackedScene>(GameView.ResourcePath);
	
	public override void _Ready()
	{
		var landscaper = LandScapers.CreateNewest();
		var board = landscaper.CreateBoard<TumbleBoard>(new LandScaperConfig
		{
			WidthInTiles = BoardView.WidthInTiles,
			HeightInTiles = BoardView.HeightInTiles,
		});
		var gameView = GameViewScene.Instantiate<GameView>();
		AddChild(gameView);

		gameView.Initialize(new TumbleGame(gameView.CreateGameContext(), board));
	}
}
