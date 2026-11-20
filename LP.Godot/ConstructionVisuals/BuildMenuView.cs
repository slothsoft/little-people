using Godot;
using LP.GodotGame.GameVisuals;
using LP.Utils;

namespace LP.GodotGame.ConstructionVisuals;

public partial class BuildMenuView : CanvasLayer
{
	private static readonly PackedScene ConstructionMenuItemView = GD.Load<PackedScene>("res://ConstructionVisuals/ConstructionMenuItemView.tscn");
	
	private GridContainer _menuItems = null!;
	private ConstructionView _constructionPreview = null!;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_menuItems = GetNode<GridContainer>("MenuItems");
		_constructionPreview = GetNode<ConstructionView>("ConstructionPreview");
	}

	public void Initialize(IGameContext gameContext)
	{
		var logger = gameContext.Logger.OfType<BuildMenuView>();
		var visualManager = gameContext.Services.GetSingleton<ConstructionVisualManager>();
			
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
			menuItem.Pressed += () =>
			{
				gameContext.Services.GetSingleton<AudioController>().PlaySfx(AudioController.SfxClick);
				var buildMode = new BuildMouseMode(gameContext, _constructionPreview, constructionDescriptor, visual);
				gameContext.Services.GetSingleton<MouseModeController>().SwitchMode(buildMode);
			};
		}
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
