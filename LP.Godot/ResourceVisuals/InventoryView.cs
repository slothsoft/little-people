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
	public string[] AlwaysShowResources { get; set; } = ResourceIds.All.ToArray();
	
	private TableView _table = null!;
	
	public override void _Ready()
	{
		_table = GetNode<TableView>("%Table");
		_table.HideHeaders = HideHeaders;
		_table.RowStyle = RowStyle;
		
		if (Engine.IsEditorHint())
		{
			var tableModel = new ResourceStorageTableModel(new Storage<IResource>(), GodotComponent.CreateEditorResourceVisualManager())
			{
				AlwaysShowResources = AlwaysShowResources,
			};
			_table.Model = tableModel;
		}
	}

	public void Initialize(IGame game, IStorage<IResource> inventory)
	{
		var visualManager = game.GameContext.GetService<ResourceVisualManager>();
		var resourceViewFactory = game.GameContext.GetService<ResourceViewFactory>();
		
		var tableModel = new ResourceStorageTableModel(inventory, visualManager)
		{
			AlwaysShowResources = AlwaysShowResources,
		};
		tableModel.HookDragAndDrop(resourceViewFactory);
		_table.Model = tableModel;
	}
}
