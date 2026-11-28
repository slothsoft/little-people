using Godot;

namespace LP.GodotGame.Common.Hud.Table;

public class TableModel<TElement> : ITableModel
{
	private List<TElement> _elements = new();
	private List<ColumnConfig<TElement>> _columns = new();

	public void AddElement(TElement element)
	{
		_elements.Add(element);
	}

	public void RemoveElement(TElement element)
	{
		_elements.Remove(element);
	}

	public int RowCount => _elements.Count;
	
	
	public void AddColumn(ColumnConfig<TElement> column)
	{
		_columns.Add(column);
	}

	public void RemoveColumn(ColumnConfig<TElement> column)
	{
		_columns.Remove(column);
	}
	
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
		var result = columnConfig.CellRenderer.Create(cellInfo, columnConfig.Getter(_elements[row]));
		ApplyWidth(result, columnConfig.Width);
		return result;
	}
}
