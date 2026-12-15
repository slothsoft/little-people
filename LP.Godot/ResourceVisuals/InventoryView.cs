using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common.Hud.Table;
using LP.GodotGame.Utils;

namespace LP.GodotGame.ResourceVisuals;

public partial class InventoryView : Container
{
	private TableView _table = null!;
	
	public override void _Ready()
	{
		_table = GetNode<TableView>("%Table");
	}

	public void Initialize(IGame game, IStorage<IResource> inventory)
	{
		var visualManager = game.GameContext.GetService<ResourceVisualManager>();
		var tableModel = new StorageTableModel<IResource>(inventory);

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

		WrapWithDragAndDropRenderer(tableModel, game);
		_table.Model = tableModel;
		return;

		ResourceVisual GetVisual(string id)
		{
			var result = visualManager.Find(id);
			result ??= ResourceVisual.Default;
			return result;
		}
	}

	private void WrapWithDragAndDropRenderer(StorageTableModel<IResource> tableModel, IGame game)
	{
		foreach (var column in tableModel.Columns)
		{
			column.CellRenderer = new DragAndDropCellRenderer(column.CellRenderer, tableModel, game);
		}
	}

	public class DragAndDropCellRenderer(ICellRenderer delegateRenderer, StorageTableModel<IResource> model, IGame game): ICellRenderer
	{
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
				var singleResource = new Resource(resource.Id);
				var viewportPosition = control.GetGlobalTransformWithCanvas() * mouseButton.Position;
				var worldPosition = control.GetViewport().GetCanvasTransform().AffineInverse() * viewportPosition;
				var worldPositionHalf = worldPosition - (BoardView.TileDisplaySize / 2).ToVector2();
				var view = game.GameContext.GetService<ResourceViewFactory>().CreateResourceAsView(singleResource, worldPositionHalf);
				view.StartDragging();
				
				game.Player.Inventory.Remove(new Resource(resource.Id, 1)
				{
					TimeLeftToSimulate = resource.TimeLeftToSimulate,
					CurrentProgress = resource.CurrentProgress,
				});
			}
		}
	}
}
