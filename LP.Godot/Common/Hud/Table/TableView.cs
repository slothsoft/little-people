using Godot;

namespace LP.GodotGame.Common.Hud.Table;

[Tool]
public partial class TableView : Control
{
	private HBoxContainer _headers = null!;
	private GridContainer _cells = null!;
	
	private ITableModel? _model;
	
	public override void _Ready()
	{
		_headers = GetNode<HBoxContainer>("%Headers");
		_cells = GetNode<GridContainer>("%Cells");
		
		if (Engine.IsEditorHint())
		{
			Model = new PreviewTableModel();
		}
	}

	public ITableModel? Model
	{
		get => _model;
		set
		{
			if (_model is not null)
			{
				_model?.OnChange -= OnModelChanged;
			}
			
			_model = value;
			
			if (_model is not null)
			{
				_model.OnChange += OnModelChanged;
			}
			
			RecreateTableNodes();
		}
	}

	private void OnModelChanged(object? _, ChangedEvent __) => RecreateTableNodes();
	
	private void RecreateTableNodes()
	{
		ClearTableNodes();
		CreateTableNodes();
	}

	private void ClearTableNodes()
	{
		foreach (var child in _headers.GetChildren())
		{
			_headers.RemoveChild(child);
			child.QueueFree();
		}
		foreach (var child in _cells.GetChildren())
		{
			_cells.RemoveChild(child);
			child.QueueFree();
		}
	}
	
	private void CreateTableNodes()
	{
		if (_model is null) return;
		
		for (var c = 0; c < _model.ColumnCount; c++)
		{
			_headers.AddChild(_model.CreateHeaderNode(c));
		}
		
			
		_cells.Columns = _model.ColumnCount;
		for (var r = 0; r < _model.RowCount; r++)
		{
			for (var c = 0; c < _model.ColumnCount; c++)
			{
				_cells.AddChild(_model.CreateCellNode(r, c));
			}
		}
	}
	

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
