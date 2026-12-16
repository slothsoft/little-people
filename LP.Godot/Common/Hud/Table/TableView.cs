using Godot;

namespace LP.GodotGame.Common.Hud.Table;

[Tool]
public partial class TableView : Control
{
	public const string ResourcePath = "res://Common/Hud/Table/TableView.tscn";

	[Export] 
	public bool HideHeaders { get;
		set
		{
			field = value;
			Headers?.Visible = !value;
		} 
	}

	[Export] 
	public TableRowStyle RowStyle { get;
		set
		{
			_originalTheme ??= Theme;
			var needsUpdate = _originalTheme != null && field != value;
			field = value;
			if (needsUpdate)
			{
				DuplicateThemeForRowStyle();
			}
		}
	}

	private ITableModel? _model;
	private Theme? _originalTheme;
	
	public override void _Ready()
	{
		Headers = GetNode<HBoxContainer>("%Headers");
		Cells = GetNode<GridContainer>("%Cells");
		
		if (Engine.IsEditorHint())
		{
			Model = new PreviewTableModel();
		}
	}

	internal HBoxContainer Headers { get; private set; } = null!;
	internal GridContainer Cells { get; private set; } = null!;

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
	
	private void DuplicateThemeForRowStyle()
	{
		if (_originalTheme is null) return;

		if (RowStyle == TableRowStyle.Alternating)
		{
			Theme = _originalTheme;
			return;
		}
		var uniformTheme = (Theme)_originalTheme.Duplicate();
		var usedType = RowStyle == TableRowStyle.AllEven ? CellInfoExtensions.VariationCellEven : CellInfoExtensions.VariationCellOdd;
		var trashType = RowStyle == TableRowStyle.AllEven ? CellInfoExtensions.VariationCellOdd : CellInfoExtensions.VariationCellEven;

		uniformTheme.SetStylebox(
			"panel",
			trashType,
			uniformTheme.GetStylebox("panel", usedType)
		);
		Theme = uniformTheme;
	}
	
	private void RecreateTableNodes()
	{
		ClearTableNodes();
		CreateTableNodes();
	}

	private void ClearTableNodes()
	{
		foreach (var child in Headers.GetChildren())
		{
			Headers.RemoveChild(child);
			child.QueueFree();
		}
		foreach (var child in Cells.GetChildren())
		{
			Cells.RemoveChild(child);
			child.QueueFree();
		}
	}
	
	private void CreateTableNodes()
	{
		if (_model is null) return;
		
		for (var c = 0; c < _model.ColumnCount; c++)
		{
			Headers.AddChild(_model.CreateHeaderNode(c));
		}
		
			
		Cells.Columns = _model.ColumnCount;
		for (var r = 0; r < _model.RowCount; r++)
		{
			for (var c = 0; c < _model.ColumnCount; c++)
			{
				Cells.AddChild(_model.CreateCellNode(r, c));
			}
		}
	}
	
	public override void _Process(double delta)
	{
	}
}
