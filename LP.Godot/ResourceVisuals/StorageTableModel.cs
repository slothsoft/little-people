using LP.GodotGame.Common.Hud.Table;

namespace LP.GodotGame.ResourceVisuals;

public class StorageTableModel<TElement> : AbstractTableModel<TElement>
	where TElement : IHasId
{
	internal readonly IStorage<TElement> Storage;
	private List<(string displayName, TElement element)> _elements;
	private readonly Func<TElement, string> _displayNameGetter;

	public StorageTableModel(IStorage<TElement> storage, Func<TElement, string>? getDisplayName = null)
	{
		Storage = storage;
		_displayNameGetter = getDisplayName ?? (e => e.Id);
		Storage.OnChange += (s, e) =>
		{
			_elements = FetchDisplayNames();
			FireOnChange();
		};
		_elements = FetchDisplayNames();
	}

	private List<(string, TElement)> FetchDisplayNames()
	{
		return Storage.Select(e => (displayName: _displayNameGetter(e), element: e)).OrderBy(ne => ne.displayName).ToList();
	}

	public override int RowCount => _elements.Count;

	public override TElement GetElement(int row)
	{
		return _elements[row].element;
	}
}
