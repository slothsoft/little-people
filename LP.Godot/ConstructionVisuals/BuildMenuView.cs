using Godot;
using LP;
using LP.GodotGame.ConstructionVisuals;
using LP.Utils;

public partial class BuildMenuView : CanvasLayer
{
	private GridContainer? _menuItems;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_menuItems = GetNode<GridContainer>("MenuItems");
	}

	public void Initialize(IGameContext gameContext)
	{
		var logger = gameContext.Logger.OfType<BuildMenuView>();
		var visualManager = gameContext.Services.GetSingleton<ConstructionVisualManager>();
			
		var index = 0;
		foreach (var constructionDescriptor in gameContext.Constructions.FindAll())
		{
			if (!constructionDescriptor.Config.ShowInMenu)
			{
				continue;
			}
			
			var visual = visualManager.FindAll().SingleOrDefault(d => d.Id == constructionDescriptor.Id);
			if (visual is null)
			{
				logger.Error($"Visual not found: {constructionDescriptor.Id}");
				continue;
			}
			
			var menuItem = new ConstructionMenuView
			{
			};
			_menuItems!.AddChild(menuItem);
			menuItem.Position = new Vector2(
				10,
				menuItem.Size.Y * index
			);
			menuItem.Pressed += () =>
			{
				logger.Info("Pressed "  + menuItem.Text);
				logger.Info("Visual present: "  + visual);
			};
			index++;
		}
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
