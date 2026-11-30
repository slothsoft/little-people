using Godot;
using LP.GodotGame.Common.Hud.Table;

public partial class TableView : Control
{
	private HBoxContainer _headers = null!;
	private GridContainer _cells = null!;
	
	public override void _Ready()
	{
		_headers = GetNode<HBoxContainer>("TwoRows/Headers");
		_cells = GetNode<GridContainer>("TwoRows/Data/Cells");
	}

	public void Initialize(ITableModel model)
	{
		for (var c = 0; c < model.ColumnCount; c++)
		{
			_headers.AddChild(model.CreateHeaderNode(c));
		}
		
			
		_cells.Columns = model.ColumnCount;
		for (var r = 0; r < model.RowCount; r++)
		{
			for (var c = 0; c < model.ColumnCount; c++)
			{
				_cells.AddChild(model.CreateCellNode(r, c));
			}
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
