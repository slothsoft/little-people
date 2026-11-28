using Godot;
using LP;
using LP.GodotGame.Common.Hud.Table;
using LP.GodotGame.ResourceVisuals;
using Resource = LP.Resource;

public partial class InventoryView : TableView
{
	public void Initialize(IGameContext gameContext, IStorage<IResource> inventory)
	{
		var visualManager = gameContext.GetService<ResourceVisualManager>();

		ResourceVisual GetVisual(string id)
		{
			var result = visualManager.Find(id);
			result ??= ResourceVisual.Default;
			return result;
		}
		
		
		var tableModel = new TableModel<IResource>();
		tableModel.AddElement(new Resource(ResourceIds.IdLog));
		tableModel.AddElement(new Resource(ResourceIds.IdLog, 5));
		tableModel.AddElement(new Resource(ResourceIds.IdLog, 12));
		foreach (var resource in inventory)
		{
			tableModel.AddElement(resource);
		}

		tableModel.AddColumn(new ColumnConfig<IResource>(string.Empty, r => GetVisual(r.Id).Texture)
		{
			CellRenderer = new TextureCellRenderer
			{
				Region = new Rect2(0, 0, 128, 128)
			},
			Width = 32,
		});
		tableModel.AddColumn(new ColumnConfig<IResource>("Resource", r => r.Id)
		{
			Width = 80,
		});
		tableModel.AddColumn(new ColumnConfig<IResource>("#", r => r.Count)
		{
			Width = 40,
		});

		Initialize(tableModel);
	}
}
