using Godot;
using LP.GodotGame.Common.Hud.Table;

namespace LP.GodotGame.ResourceVisuals;

[Tool]
public partial class InventoryView : Control
{
	[Export] 
	public bool HideHeaders { get;
		set
		{
			field = value;
			_table?.HideHeaders = value;
		} 
	}

	[Export] 
	public TableRowStyle RowStyle { get;
		set
		{
			field = value;
			_table?.RowStyle = value;
		}
	}
	
	[Export]
	public string[] AlwaysShowResourceIds { get;
		set
		{
			field = value;
			var model = _table?.Model as ResourceStorageTableModel;
			model?.AlwaysShowResourceIds = AlwaysShowResourceIds;
		} 
	} = ResourceIds.All.ToArray();
	[Export]
	public string[]? OnlyShowResourceIds { get;
		set
		{
			field = value;
			var model = _table?.Model as ResourceStorageTableModel;
			model?.ElementFilter = ShouldShowResource;
		} }
	
	private TableView _table = null!;
	
	public override void _Ready()
	{
		_table = GetNode<TableView>("%Table");
		_table.HideHeaders = HideHeaders;
		_table.RowStyle = RowStyle;
		
		if (Engine.IsEditorHint())
		{
			_table.Model = new ResourceStorageTableModel(new Storage<IResource>(), GodotComponent.CreateEditorResourceVisualManager())
			{
				AlwaysShowResourceIds = AlwaysShowResourceIds,
				ElementFilter = ShouldShowResource,
			};
		}
	}
	
	private bool ShouldShowResource(IResource resource) => OnlyShowResourceIds == null || OnlyShowResourceIds.Length == 0 || OnlyShowResourceIds.Contains(resource.Id);
	

	public void Initialize(IGame game, IStorage<IResource> inventory)
	{
		var visualManager = game.GameContext.GetService<ResourceVisualManager>();
		var resourceViewFactory = game.GameContext.GetService<ResourceViewFactory>();

		var tableModel = new ResourceStorageTableModel(inventory, visualManager)
		{
			AlwaysShowResourceIds = AlwaysShowResourceIds,
			ElementFilter = ShouldShowResource,
		};
		tableModel.HookDragAndDrop(resourceViewFactory);
		_table.Model = tableModel;
	}
}
