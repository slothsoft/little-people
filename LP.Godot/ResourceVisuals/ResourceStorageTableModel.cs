using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common.Hud.Table;
using LP.GodotGame.Utils;

namespace LP.GodotGame.ResourceVisuals;

public sealed class ResourceStorageTableModel : StorageTableModel<IResource>
{
	public string[] AlwaysShowResources { get; set; } = [ ResourceIds.IdLog, ResourceIds.IdStone ];

	public ResourceStorageTableModel(IStorage<IResource> storage, ResourceVisualManager visualManager) : base(storage)
	{
		AddColumn(new ColumnConfig<IResource>(string.Empty, r => GetVisual(r.Id).Texture)
		{
			CellRenderer = new TextureCellRenderer
			{
				Region = new Rect2(0, 0, 128, 128)
			},
			Width = 32,
		});
		AddColumn(new ColumnConfig<IResource>("Resource", r => r.Id)
		{
			Width = 80,
		});
		AddColumn(new ColumnConfig<IResource>("#", r => r.Count)
		{
			Width = 40,
		});
		
		foreach (var alwaysShowResource in AlwaysShowResources)
		{
			storage.Add(new Resource(alwaysShowResource, 0));
		}
		
		ResourceVisual GetVisual(string id)
		{
			var result = visualManager.Find(id);
			result ??= ResourceVisual.Default;
			return result;
		}
	}

	public override void AddColumn(ColumnConfig<IResource> column)
	{
		column.CellRenderer = new DragAndDropCellRenderer(column.CellRenderer, this);
		base.AddColumn(column);
	}

	public void HookDragAndDrop(ResourceViewFactory resourceViewFactory)
	{
		foreach (var dragAndDropCellRenderer in Columns
					 .Select(c => c.CellRenderer)
					 .OfType<DragAndDropCellRenderer>())
		{
			dragAndDropCellRenderer.ResourceViewFactory = resourceViewFactory;
		}
	}

	/// <summary>
	/// 
	/// </summary>
	/// <param name="delegateRenderer"></param>
	/// <param name="model"></param>
	public class DragAndDropCellRenderer(ICellRenderer delegateRenderer, StorageTableModel<IResource> model): ICellRenderer
	{
		public ResourceViewFactory? ResourceViewFactory { get; set; }
		
		public Control Create(CellInfo info, object value)
		{
			var resource = model.GetElement(info.Row);
			var result = delegateRenderer.Create(info, value);
			result.GuiInput += e => OnInputEvent(e, result, resource);
			return result;
		}
		
		private void OnInputEvent(InputEvent @event, Control control, IResource resource)
		{
			if (@event is not InputEventMouseButton mouseButton) return;
			if (mouseButton.ButtonIndex != MouseButton.Left) return;

			if (mouseButton.Pressed && resource.Count > 0)
			{
				if (ResourceViewFactory == null)
				{
					// we cannot drag and drop if we do not know where the resource will land
					// see HookDragAndDrop(...)
					return;
				}
				var singleResource = new Resource(resource.Id);
				var viewportPosition = control.GetGlobalTransformWithCanvas() * mouseButton.Position;
				var worldPosition = control.GetViewport().GetCanvasTransform().AffineInverse() * viewportPosition;
				var worldPositionHalf = worldPosition - (BoardView.TileDisplaySize / 2).ToVector2();
				var view = ResourceViewFactory.CreateResourceAsView(singleResource, worldPositionHalf);
				view.StartDragging();
				
				model.Storage.Remove(new Resource(resource.Id, 1)
				{
					TimeLeftToSimulate = resource.TimeLeftToSimulate,
					CurrentProgress = resource.CurrentProgress,
				});
			}
		}
	}
}
