using Godot;

namespace LP.GodotGame.Common.Hud.Table;

public abstract class AbstractTableModel<TElement> : ITableModel
{
	public List<ColumnConfig<TElement>> Columns { get; } = new();

	public abstract int RowCount { get; }
	public event EventHandler<ChangedEvent>? OnChange;
	
	public virtual void AddColumn(ColumnConfig<TElement> column)
	{
		Columns.Add(column);
	}

	public void RemoveColumn(ColumnConfig<TElement> column)
	{
		Columns.Remove(column);
	}
	
	protected void FireOnChange(params TElement[] elements) => OnChange?.Invoke(this, new ChangedEvent<TElement>(elements));

	public int ColumnCount => Columns.Count; 
	
	public Control CreateHeaderNode(int column)
	{
		var columnConfig = Columns[column];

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
		var columnConfig = Columns[column];
		var cellInfo = new CellInfo(column, row);
		var result = columnConfig.CellRenderer.Create(cellInfo, columnConfig.Getter(GetElement(row)));
		ApplyWidth(result, columnConfig.Width);
		return result;
	}

	public abstract TElement GetElement(int row);
}
