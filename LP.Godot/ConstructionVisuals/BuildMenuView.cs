using Godot;
using LP;
using LP.GodotGame.ConstructionVisuals;

public partial class BuildMenuView : CanvasLayer
{
	private Node2D? _menuContainer;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_menuContainer = new Node2D
		{
			Name = "Menu Items"
		};
		AddChild(_menuContainer);
	}

	public void Initialize(IGameContext gameContext)
	{
		var visualManager = gameContext.Services.GetSingleton<ConstructionVisualManager>();
			
		var index = 0;
		foreach (var constructionDescriptor in gameContext.Constructions.FindAll())
		{
			var visual = visualManager.FindAll().SingleOrDefault(d => d.Id == constructionDescriptor.Id);
			var button = new Button
			{
				Text = constructionDescriptor.ConstructionType.Name,
				Position = new Vector2(
					10,
					30 * index
				), 
			};
			button.Pressed += () =>
			{
				gameContext.Logger.Info("Pressed "  + button.Text);
				gameContext.Logger.Info("Visual present: "  + visual);
			};
			_menuContainer!.AddChild(button);
			index++;
		}
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
