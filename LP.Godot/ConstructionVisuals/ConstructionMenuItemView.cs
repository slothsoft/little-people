using Godot;
using LP;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.ConstructionVisuals;
using LP.Utils;

public partial class ConstructionMenuView : Button
{
	internal static readonly Vector2 ItemSize = new(BoardView.TileDisplaySize.X * 3, BoardView.TileDisplaySize.Y * 3);
	internal static readonly Vector2 SpriteSize = new(BoardView.TileDisplaySize.X * 2.8f, BoardView.TileDisplaySize.Y * 2.8f);
	
	private ILogger _logger;
	private ConstructionView _constructionView;
	private Label _name;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_constructionView = GetNode<ConstructionView>("ConstructionView");
		_constructionView.DisplaySize = SpriteSize;
		
		_name = GetNode<Label>("Name");

		Size = ItemSize;
	}

	public void Initialize(IGameContext gameContext, ConstructionDescriptor descriptor, ConstructionVisual visual)
	{
		_logger = gameContext.Logger.OfType<ConstructionMenuView>();
		if (_constructionView is null || _name is null)
		{
			_logger.Error("One of the components on this view is null!");
			return;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
