using Godot;
using LP.Constructions;
using LP.GameModes;
using LP.GameModes.Classic;
using LP.Services;

namespace LP.GodotGame.BoardVisuals;

public partial class ClassicBoardScene : Node2D
{
	private static readonly PackedScene BoardViewScene = GD.Load<PackedScene>("res://BoardVisuals/BoardView.tscn");
		
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var landscaper = LandScapers.CreateNewestClassic();
		ClassicBoard board = landscaper.Create(new LandScaperConfig
		{
			WidthInTiles = BoardView.WidthInTiles,
			HeightInTiles = BoardView.HeightInTiles,
		});
		var boardView = BoardViewScene.Instantiate<BoardView>();
		AddChild(boardView);
		new ClassicGame(new GameContext(new ConstructionsComponent(), new GodotComponent()), board);
		boardView.Initialize(board);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
