using Godot;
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
		Storage.OnChange += (_, _) => OnStorageChanged();
		_elements = FetchDisplayNames();
	}

	public Func<TElement, bool> ElementFilter
	{
		get;
		set
		{
			field = value;
			OnStorageChanged();
		}
	} = _ => true;

	public TElement[]? AlwaysShowElements
	{
		get;
		set
		{
			field = value;
			OnStorageChanged();
		}
	}

	private void OnStorageChanged()
	{
		_elements = FetchDisplayNames();
		FireOnChange();
	}

	private List<(string, TElement)> FetchDisplayNames()
	{
		var result = Storage
			.Where(ElementFilter)
			.Select(e => (displayName: _displayNameGetter(e), element: e))
			.ToList();
		if (AlwaysShowElements != null)
		{
			foreach (var alwaysShowElement in AlwaysShowElements)
			{
				if (!result.Any(ie => ie.element.Id == alwaysShowElement.Id))
				{
					result.Add((_displayNameGetter(alwaysShowElement), alwaysShowElement));
				}
			}
		}
		result.Sort((a, b) => string.Compare(a.displayName, b.displayName, StringComparison.Ordinal));
	    return result;
	}

	public override int RowCount => _elements.Count;

	public override TElement GetElement(int row)
	{
		return _elements[row].element;
	}
}
