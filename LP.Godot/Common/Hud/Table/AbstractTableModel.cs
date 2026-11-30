using Godot;

namespace LP.GodotGame.Common.Hud.Table;

public abstract class AbstractTableModel<TElement> : ITableModel
{
	private List<ColumnConfig<TElement>> _columns = new();

	public abstract int RowCount { get; }
	public event EventHandler<ChangedEvent>? OnChange;
	
	public void AddColumn(ColumnConfig<TElement> column)
	{
		_columns.Add(column);
	}

	public void RemoveColumn(ColumnConfig<TElement> column)
	{
		_columns.Remove(column);
	}
	
	protected void FireOnChange(params TElement[] elements) => OnChange?.Invoke(this, new ChangedEvent<TElement>(elements));

	public int ColumnCount => _columns.Count; 
	
	public Control CreateHeaderNode(int column)
	{
		var columnConfig = _columns[column];

		var headerInfo = new CellInfo(column);
		var result = columnConfig.HeaderRenderer.Create(headerInfo, columnConfig.Title);
		ApplyWidth(result, columnConfig.Width);
		return result;
	}

	private void ApplyWidth(Control node, float width)
	{
		if (node is not null)
		{
			node.CustomMinimumSize = new Vector2(width, node.CustomMinimumSize.Y);
			node.CustomMaximumSize = new Vector2(width, node.CustomMaximumSize.Y);
		}
	}
	
	public Control CreateCellNode(int row, int column)
	{
		var columnConfig = _columns[column];
		var cellInfo = new CellInfo(column, row);
		var result = columnConfig.CellRenderer.Create(cellInfo, columnConfig.Getter(GetElement(row)));
		ApplyWidth(result, columnConfig.Width);
		return result;
	}

	protected abstract TElement GetElement(int row);
}
