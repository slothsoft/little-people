using Godot;
using LP.GameModes;

namespace LP.GodotGame.BoardVisuals;

public partial class ClassicBoardScene : Node2D
{
	private static readonly PackedScene BoardViewScene = GD.Load<PackedScene>("res://BoardDisplay/BoardView.tscn");
		
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var landscaper = LandScapers.CreateNewestClassic();
		IBoard board = landscaper.Create(new LandScaperConfig
		{
			WidthInTiles = BoardView.WidthInTiles,
			HeightInTiles = BoardView.HeightInTiles,
		});
		var boardView = BoardViewScene.Instantiate<BoardView>();
		AddChild(boardView);
		boardView.Initialize(board);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
