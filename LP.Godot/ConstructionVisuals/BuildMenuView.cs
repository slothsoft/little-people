using Godot;
using LP.Utils;

namespace LP.GodotGame.ConstructionVisuals;

public partial class BuildMenuView : CanvasLayer
{
	private static readonly PackedScene ConstructionMenuItemView = GD.Load<PackedScene>("res://ConstructionVisuals/ConstructionMenuItemView.tscn");
	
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
			
			var menuItem =	ConstructionMenuItemView.Instantiate<ConstructionMenuItemView>();
			_menuItems!.AddChild(menuItem);
			menuItem.Initialize(gameContext, constructionDescriptor, visual);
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
