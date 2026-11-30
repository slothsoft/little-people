using LP.GodotGame.Common.Hud.Table;

namespace LP.GodotGame.ResourceVisuals;

public class StorageTableModel<TElement> : AbstractTableModel<TElement>
	where TElement : IHasId
{
	private readonly IStorage<TElement> _storage;
	private List<(string displayName, TElement element)> _elements;
	private readonly Func<TElement, string> _displayNameGetter;

	public StorageTableModel(IStorage<TElement> storage, Func<TElement, string>? getDisplayName = null)
	{
		_storage = storage;
		_displayNameGetter = getDisplayName ?? (e => e.Id);
		_storage.OnChange += (s, e) =>
		{
			_elements = FetchDisplayNames();
			FireOnChange();
		};
		_elements = FetchDisplayNames();
	}

	private List<(string, TElement)> FetchDisplayNames()
	{
		return _storage.Select(e => (displayName: _displayNameGetter(e), element: e)).OrderBy(ne => ne.displayName).ToList();
	}

	public override int RowCount => _elements.Count;

	protected override TElement GetElement(int row)
	{
		return _elements[row].element;
	}
}
