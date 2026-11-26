using Godot;
using LP.GameModes;
using LP.GameModes.Tumble;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common.Hud.Table;

namespace LP.GodotGame.GameVisuals;

public partial class TumbleGameScene : Node2D
{
	private static readonly PackedScene GameViewScene = GD.Load<PackedScene>("res://GameVisuals/GameView.tscn");
	
	private TableView _table;
		
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var landscaper = LandScapers.CreateNewest<TumbleBoard>();
		var board = landscaper.Create(new LandScaperConfig
		{
			WidthInTiles = BoardView.WidthInTiles,
			HeightInTiles = BoardView.HeightInTiles,
		});
		var gameView = GameViewScene.Instantiate<GameView>();
		AddChild(gameView);

		gameView.Initialize(new TumbleGame(gameView.CreateGameContext(), board));
		
		var tableModel = new TableModel<string>();
		tableModel.AddElement("A");
		tableModel.AddElement("B");
		tableModel.AddElement("C");
		
		tableModel.AddColumn(new ColumnConfig<string>("1. Spalte", s => s)
		{
			Width = 70,
		});
		tableModel.AddColumn(new ColumnConfig<string>("2. Spalte", s => s.ToLower())
		{
			Width = 100,
		});
		tableModel.AddColumn(new ColumnConfig<string>("3. Spalte", s => s + s + s));
		
		_table = GetNode<TableView>("TableView");
		_table.Initialize(tableModel);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
