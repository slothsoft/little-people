using Godot;
using LP.GodotGame.Common.Hud;
using LP.GodotGame.Utils;
using LP.Utils;
using AudioController = LP.GodotGame.Common.Controllers.AudioController;
using MouseModeController = LP.GodotGame.Common.Controllers.MouseModeController;

namespace LP.GodotGame.ConstructionVisuals;

[Tool]
public partial class BuildMenuView : CanvasLayer
{
	private static readonly PackedScene ConstructionMenuItemView = GD.Load<PackedScene>("res://ConstructionVisuals/ConstructionMenuItemView.tscn");
	
	private GridContainer _menuItems = null!;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_menuItems = GetNode<GridContainer>("MenuItems");
	}

	public void Initialize(IGame game, ConstructionVisualView constructionPreview)
	{
		var gameContext = game.GameContext;
		var logger = gameContext.Logger.OfType<BuildMenuView>();
		var visualManager = gameContext.Services.GetSingleton<ConstructionVisualManager>();
			
		foreach (var constructionDescriptor in gameContext.Constructions.FindAll())
		{
			if (!constructionDescriptor.ShowInMenu)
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
				gameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxClick);
				var buildMode = new BuildMouseMode(game, constructionPreview, constructionDescriptor, visual);
				gameContext.GetService<MouseModeController>().SwitchMode(buildMode);
			};
		}
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
