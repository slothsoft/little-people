namespace LP.GodotGame.Common.Hud.Table;

public class TableModel<TElement> : AbstractTableModel<TElement>
{
	private readonly List<TElement> _elements = new();

	public override int RowCount => _elements.Count;
	
	public void AddElement(TElement element)
	{
		_elements.Add(element);
		FireOnChange(element);
	}

	public void RemoveElement(TElement element)
	{
		_elements.Remove(element);
		FireOnChange(element);
	}

	public override TElement GetElement(int row)
	{
		return _elements[row];
	}
}
